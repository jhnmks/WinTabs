> **BLUF:** Fix the confirmed crashes and incomplete code, make tab switching more reliable without stealing focus, and verify everything with automated and real-world tests.

## Execution checklist

**Review baseline:** starting commit `4a1295ac9dac22d6f6c1279aba055a38de9ad95b`; the working tree contained only this untracked checklist. The pre-change Release build completed with zero warnings and zero errors.

- [x] Complete the `ICollection<T>` behavior in [CircularBuffer.cs](C:/Users/imokos/Desktop/Projects/WinTabs/wintabs/Utilities/CircularBuffer.cs#L118): return valid `Count` and `IsReadOnly` values, replace the recursive `Contains`, implement `CopyTo` and `Remove`, reject negative indexes, clear removed references, and preserve circular ordering.
- [x] Add focused regression coverage in [CircularBufferTest.cs](C:/Users/imokos/Desktop/Projects/WinTabs/wintabs.Tests/Utilities/CircularBufferTest.cs) for wrapped buffers, collection properties, null-safe equality, first-duplicate removal, copying, null/negative/insufficient-space copy failures, invalid indexes, and the former recursion failure.
- [x] Harden the bounded foreground-activation retry in [FocusHelper.cs](C:/Users/imokos/Desktop/Projects/WinTabs/wintabs/Utilities/FocusHelper.cs#L72): check for success over a maximum 250 ms (six checks separated by five 50 ms waits), retry activation once at 100 ms while the foreground is unchanged or temporarily absent, and cancel immediately when a newer request arrives or a nonzero unrelated foreground window appears.
- [x] Extend [FocusHelperTest.cs](C:/Users/imokos/Desktop/Projects/WinTabs/wintabs.Tests/Utilities/FocusHelperTest.cs#L11) with scripted delayed-success through the final check, retry-limit, newer-request cancellation, and unrelated-foreground-switch cases.
- [x] Add a serialized, last-request-wins startup-setting coordinator in [Autostart.cs](C:/Users/imokos/Desktop/Projects/WinTabs/wintabs/Utilities/Autostart.cs#L11), always re-reading the authoritative registry state after success or failure.
- [x] Replace unsafe task continuations in [SettingsViewModel.cs](C:/Users/imokos/Desktop/Projects/WinTabs/wintabs/ViewModels/SettingsViewModel.cs#L29) with the guarded coordinator, log failures, display only the latest authoritative state, and prevent unobserved exceptions.
- [x] Add runnable coordinator tests in [AutostartTest.cs](C:/Users/imokos/Desktop/Projects/WinTabs/wintabs.Tests/Utilities/AutostartTest.cs) for success, operation failure with authoritative re-read, and rapid overlapping requests where the last request wins.
- [x] Make the machine-dependent check in [TilingWorkspaceTest.cs](C:/Users/imokos/Desktop/Projects/WinTabs/wintabs.Tests/TilingWorkspaceTest.cs#L1237) inconclusive only for HRESULT `0x80070005` (`E_ACCESSDENIED`), and add tests proving other exceptions remain failures. `[⚠️ UNVERIFIED]` This HRESULT is the observed restricted-session boundary and must be confirmed on an unrestricted desktop.
- [x] Run the full solution tests in Release (`dotnet test wintabs.sln -c Release --no-restore --verbosity minimal`): 177 passed and the restricted-COM environment check was skipped. The equivalent Debug build was blocked because a running WinTabs process owns its executable; it was not terminated.
- [x] Run `dotnet build wintabs.sln -c Release --no-restore --verbosity minimal` and require zero new warnings or errors; result: zero warnings and zero errors.

## Deferred empirical tests

- [ ] `[⚠️ UNVERIFIED]` In an unrestricted interactive Windows desktop session, repeatedly click rapidly between tabs from different applications and confirm every final click focuses the requested tab.
- [ ] `[⏳ ACK]` While a tab activation retry is pending, deliberately Alt+Tab to an unrelated application and confirm WinTabs does not pull focus back.
- [ ] `[⏳ ACK]` Toggle “run at startup” once with normal registry access and once with registry access denied; confirm the UI stays responsive and the displayed value matches the actual setting.

## Exclusions and accepted rationales

- No user-agreed exclusions.
- All five Goldfish spec-review findings were accepted as checklist revisions; no findings were contested.

---

### 🔍 Assumption Lifecycle Legend:

- `[⚠️ UNVERIFIED]`: Siloed external contract. Requires indisputable evidence to verify.
- `[⏳ ACK]`: Acknowledged assumption. Factual evidence unavailable; risk accepted and opaque-box empirical test strictly scheduled.
