"""Read the actual embedded field trees and selected objects of the Quest Unity 2.x files."""
from dataclasses import dataclass
import struct


@dataclass
class Field:
    type: str
    name: str
    size: int
    version: int
    flags: int
    children: list


class Cursor:
    def __init__(self, data, offset):
        self.data = data
        self.offset = offset

    def read(self, fmt):
        values = struct.unpack_from('<' + fmt, self.data, self.offset)
        self.offset += struct.calcsize('<' + fmt)
        return values[0] if len(values) == 1 else values

    def cstring(self):
        end = self.data.index(0, self.offset)
        text = self.data[self.offset:end].decode('utf-8')
        self.offset = end + 1
        return text

    def field(self):
        kind, name = self.cstring(), self.cstring()
        size, index, is_array, version, flags, count = self.read('iiiiIi')
        if not 0 <= count <= 100000:
            raise ValueError(f'Bad child count for {kind} {name}: {count}')
        return Field(kind, name, size, version, flags, [self.field() for _ in range(count)])

    def value(self, node):
        kind = node.type
        if kind == 'string':
            length = self.read('i')
            value = self.data[self.offset:self.offset + length].decode('utf-8')
            self.offset += length
            # Native strings commonly set AlignBytes on their Array child. Some
            # 2.5 MonoBehaviour fields put the next PPtr immediately after UTF-8.
            if node.children and node.children[0].flags & 0x4000:
                self.offset = (self.offset + 3) & ~3
        elif kind == 'Array':
            length = self.read('i')
            if not 0 <= length <= 1000000:
                raise ValueError(f'Invalid array length {length} at {self.offset:#x}')
            value = [self.value(node.children[1]) for _ in range(length)]
        elif node.children:
            if len(node.children) == 1 and node.children[0].type == 'Array':
                value = self.value(node.children[0])
            else:
                value = {child.name: self.value(child) for child in node.children}
        else:
            fmt = {'float': 'f', 'double': 'd', 'bool': '?', 'char': 'B', 'UInt8': 'B',
                   'SInt8': 'b', 'unsigned char': 'B', 'short': 'h', 'SInt16': 'h',
                   'unsigned short': 'H', 'UInt16': 'H', 'int': 'i', 'SInt32': 'i',
                   'unsigned int': 'I', 'UInt32': 'I', 'long long': 'q', 'SInt64': 'q',
                   'UInt64': 'Q', 'unsigned long long': 'Q'}.get(kind)
            if fmt is None:
                raise ValueError(f'Unsupported leaf {kind} {node.name} ({node.size} bytes)')
            value = self.read(fmt)
        if node.flags & 0x4000:
            self.offset = (self.offset + 3) & ~3
        return value


class SerializedFile:
    def __init__(self, data):
        self.data = data
        meta_size, file_size, version, start = struct.unpack_from('>4I', data)
        if version != 6 or file_size != len(data) or data[-meta_size] != 0:
            raise ValueError('Expected a complete little-endian v6 serialized file')
        self.start = start
        cursor = Cursor(data, len(data) - meta_size + 1)
        self.types = {}
        for _ in range(cursor.read('i')):
            type_id = cursor.read('i')
            self.types[type_id] = cursor.field()
        self.objects = {}
        for _ in range(cursor.read('i')):
            key, offset, length, type_id, class_id, destroyed = cursor.read('iIiiHH')
            self.objects[key] = (start + offset, length, type_id, class_id)
        self.dependencies = []
        for _ in range(cursor.read('i')):
            asset = cursor.cstring()
            cursor.offset += 20
            self.dependencies.append((cursor.cstring(), asset))

    def object(self, key):
        offset, length, type_id, class_id = self.objects[key]
        cursor = Cursor(self.data, offset)
        result = cursor.value(self.types[type_id])
        if cursor.offset != offset + length:
            raise ValueError(f'Object {key}:{type_id} consumed {cursor.offset - offset}, expected {length}')
        return result
