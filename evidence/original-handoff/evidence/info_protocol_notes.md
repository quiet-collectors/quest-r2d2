# Info endpoint: static inspection of the supplied 1.7.3c game

Status: static IL analysis only. No game executable, original DLL, HTTP server or patch was run. The response examples below were encoded/decoded with an independent Python transliteration of the inspected codec, not tested inside Unity Web Player.

## Confirmed protocol

`SceneMasterFG.Start` reads the `be` startup parameter and calls `LegoBackEnd.SetURI`. The supplied launcher has `be=Info`. This is a relative backend endpoint address, not an asset filename or a local-save flag.

`LegoBackEndHttpUtil.PostMethod` constructs a Unity `WWWForm` with fields `Input` (encoded command) and `GameId` (39), then calls `new WWW(LegoBackEnd.URI, form)`. The program requests a form POST. Flashpoint's exact logged transport should be checked at the actual request boundary if it is displayed differently.

The initial plaintext command is `<root method="getloginurl"></root>`.

`LegoEncryptionSystem.Encrypt` applies its UTF-8 conversion, XORs bytes with the repeating game-specific embedded key, and uses the ordinary Base64 alphabet. `Decrypt` reverses this. For the ASCII examples here, the conversion is unambiguous. The field key is implementation data from this game's binary; no real user credentials are involved.

Responses are expected to be well-formed outer XML containing the encoded payload in a text node, e.g. `<string>CIPHERTEXT</string>`. `LegoBackEndResponseParser.ParseFirstResponse` iterates through XML and returns the last `XmlNodeType.Text` node. It does not read CDATA and does not check the outer element name or namespace.

For `getloginurl`, `CommandEnd` decrypts that text, checks for `method="getloginurl"`, and returns the string between literal `<loginurl>` and `</loginurl>` tags. Use a valid XML root in the inner payload as later commands parse that payload as XML.

`CommResult`: 0=DONE_OK, 1=DONE_TIMEOUT, 2=DONE_ERROR, 3=DONE_NOT_LOGGED, 4=IN_PROGRESS.

HTTP error (including a failing 404) is handled before response parsing: the command gets DONE_ERROR and invokes its callback. The timeout is 30 seconds. A successful transport with an empty body is also treated as failure in GetURLs.CommandEnd. Arbitrary HTML/plain XML is not a valid backend reply and can produce XML or decoding exceptions, because those paths contain no local exception handlers.

Further static caution: `decodeBase64` does not validate the input alphabet or length. `utf8Decode` advances its input index only for recognized leading-byte branches; invalid decoded leading bytes can leave the index unchanged and loop. That makes malformed response placeholders especially unsuitable. This is a property of the inspected code, not evidence that such a response occurred in the supplied session.

## Minimal well-formed diagnostic replies

Plaintext getloginurl reply:

`<root method="getloginurl"><loginurl></loginurl></root>`

Corresponding outer response:

`<string>DUUpWzIQWV1ZWysnfw9TVEBaQl8sXjZfXhIJCilcUChfTTdcDwtpWClXXVZYQSh9fgJGXltCEw==</string>`

By the inspected parser this returns DONE_OK and an empty login URL. This is a protocol test value, not a fully functional login page.

An explicit guest-token reply can decrypt to:

`<root method="gettoken"><token></token><username></username></root>`

Corresponding outer response:

`<string>DUUpWzIQWV1ZWysnfw9TVEBCQlMgXmETDkRYXSBdCX0eTCpbVFl4CDNDUUpDUikmfBEbREdTX1YkXSYTDh9FWSpHCQ==</string>`

This deliberately returns DONE_NOT_LOGGED: `ParseGetTokenResponse` initializes the username to an empty string and `LegoBackEndGetToken.CommandEnd` maps that to NOT_LOGGED_IN. It is an expected guest state, not a transport error.

The getloginurl response above also produces DONE_NOT_LOGGED if reused for gettoken: the token parser does not verify its method attribute, ignores the loginurl element, and leaves username empty. Thus a single static encoded response could satisfy the first getloginurl exchange and produce a valid guest result for the following gettoken exchange. It does not implement a general backend. Actual Flashpoint POST-to-file behavior and Unity UI completion must still be tested in an isolated copy before recommending it.

## Why successful GetURLs is not a complete fix

Successful `GuiTextScrollManager.OnGetURLDone` immediately calls `BackEnd.Load`; with the shipped `_useBackEnd=true`, that starts gettoken. A nonempty username causes a getstate call. Successful profile loading then starts Grid.Load/getgridstatus. Saving results can subsequently call savestate, grid methods and highscore methods.

Returning a fake successful username therefore requires a stateful, method-aware backend or correctly replacing those interfaces in the client. A generic one-line response cannot be assumed to support all later commands.

The guest result instead follows existing login-popup logic. `GuiConnectionPopup.continueWithoutSaving` marks persistence disabled, hides the popup and fades into the next part of the game. This route does not restore persistent progress. It also does not establish that the independently observed gray screen on selecting a mission is caused by the Info failure: that failure is earlier in startup and the provided session has already reached the galaxy map.

## Stage-1 experimental scope

If the next agent tests an Info stub, it must do so as one isolated, reversible diagnostic change with baseline logs and repeatability checks. Compare whether the getURLs error disappears, whether guest handling completes, and whether mission selection still crashes. Do not equate removing a 404 with repairing the native runtime or graphics path. Do not supply an empty Info file or unencoded placeholder HTML as a protocol fix.

## Evidence files

- `info_protocol.il.txt`: endpoint, HTTP form, command lifecycle, outer parser, codec.
- `info_followup.il.txt`: gettoken and state-loading transition.
- `info_guest.il.txt`: guest popup and continue-without-saving path.
- `info_more_commands.il.txt`: follow-on grid/highscore commands.
- `info_protocol_response_examples.json`: ASCII response examples with independent codec roundtrip checks.

These are investigation intermediates, not an installed patch or tested game build.
