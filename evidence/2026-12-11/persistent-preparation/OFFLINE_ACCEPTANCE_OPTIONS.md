# Offline acceptance options — planning only

No firewall rule, adapter state, route, DNS, proxy or network setting was changed by this review. An observed lack of external connections is not proof that the game works without network access.

## Recommended: user-controlled disconnection during the final full mission

Prepare the instructions and local evidence capture before disconnecting, because this chat may lose connectivity. Use the persistently integrated host and the original game ZIP after the independent installation checks pass.

1. Close the game and Flashpoint completely; record that their processes have exited.
2. The user disconnects Wi-Fi/Ethernet and any alternative Internet connection. The agent should not disable the user's adapters automatically.
3. Start Flashpoint cold, launch this game normally, choose Continue without saving when the unavailable backend is reported, select a character, open the lobby map and select a ship. Record the mission card and Start button.
4. Start and complete a mission, then return to the lobby through the game's normal flow. Record the completion and lobby screens and their times. Merely loading or briefly controlling the level does not pass this criterion.
5. Preserve the Unity log and local server evidence before another game launch can replace them; close the game, reconnect and report the result.

Expected evidence includes the original unity3d response hash, game-specific wrapper and original Unity module paths/hashes, the uninterrupted Unity log, mission completion and lobby observations, and a recorded offline interval. Read-only adapter/route snapshots before and during the test may support that interval. Disk caches and existing saves must not be deleted to manufacture a cold run.

## Alternative: temporary application-specific outbound blocking

Windows Firewall can scope an outbound rule to an executable path and remote address ranges. This is path-scoped, not PID-scoped, and requires privileged firewall changes. A rule for only the copied browser/plugin is insufficient: the T04 process inventory shows the game uses the loopback proxy at 127.0.0.1:22500, whose Flashpoint Game Server process can itself retrieve external resources. A rigorous test would also cover the relevant server, PHP and launcher executables while preserving loopback traffic.

If selected later, use uniquely named rules, exact owned paths, IPv4 and IPv6 non-loopback ranges, receipts, and guaranteed cleanup. Do not combine a blanket block with a loopback allow and assume the allow wins: explicit block rules take precedence. No such rules have been prepared or applied here, since the user-controlled disconnection is simpler and avoids changing system policy. [Microsoft rule precedence](https://learn.microsoft.com/windows/security/operating-system-security/network-security/windows-firewall/rules), [New-NetFirewallRule program/address scope](https://learn.microsoft.com/en-us/powershell/module/netsecurity/new-netfirewallrule?view=windowsserver2025-ps).
