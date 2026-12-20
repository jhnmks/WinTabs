using System;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using wintabs.Utilities;

namespace wintabs.Tests.Utilities
{
    [TestClass]
    public class FocusHelperTest
    {
        [TestMethod]
        public async Task AcceptedRequestIsVerifiedAndRetriedIfNecessary()
        {
            IntPtr current = new(1), target = new(2);
            int attempts = 0;
            var result = await FocusHelper.ActivateTabAsync(target, () => current, hwnd =>
            {
                if (++attempts == 2) current = hwnd;
                return true;
            }, () => true, () => Task.CompletedTask);
            Assert.AreEqual(FocusHelper.ActivationResult.Activated, result);
            Assert.AreEqual(2, attempts);
        }

        [DataTestMethod]
        [DataRow(false)]
        [DataRow(true)]
        public async Task NewRequestOrForegroundSwitchCancelsRetry(bool newRequest)
        {
            IntPtr current = new(1);
            int attempts = 0;
            bool valid = true;
            var result = await FocusHelper.ActivateTabAsync(new(2), () => current, _ => { attempts++; return false; },
                () => valid, () =>
                {
                    if (newRequest) valid = false;
                    else current = new(3);
                    return Task.CompletedTask;
                });
            Assert.AreEqual(FocusHelper.ActivationResult.Superseded, result);
            Assert.AreEqual(1, attempts);
        }

        [TestMethod]
        public async Task UnusableForegroundIsActivatedInsteadOfTreatedAsDone()
        {
            // A hidden embedded window holding the foreground is reported as no usable foreground at all.
            IntPtr current = IntPtr.Zero, target = new(2);
            int attempts = 0;
            var result = await FocusHelper.ActivateTabAsync(target, () => current, hwnd =>
            {
                attempts++;
                current = hwnd;
                return true;
            }, () => true, () => Task.CompletedTask);
            Assert.AreEqual(FocusHelper.ActivationResult.Activated, result);
            Assert.AreEqual(1, attempts);
        }

        [DataTestMethod]
        [DataRow(true)]
        [DataRow(false)]
        public async Task OnlyActivatedWindowIsBroughtToTop(bool accepted)
        {
            // An already active window is raised too: it can be active but hidden behind another tab.
            IntPtr current = accepted ? new(2) : new(1);
            IntPtr raised = IntPtr.Zero;
            var result = await FocusHelper.ActivateTabAsync(new(2), () => current, _ => false,
                () => true, () => Task.CompletedTask, hwnd => raised = hwnd);
            Assert.AreEqual(accepted ? FocusHelper.ActivationResult.Activated : FocusHelper.ActivationResult.Refused, result);
            Assert.AreEqual(accepted ? new IntPtr(2) : IntPtr.Zero, raised);
        }

        [TestMethod]
        public async Task PersistentRefusalStopsAfterOneRetry()
        {
            int attempts = 0;
            var result = await FocusHelper.ActivateTabAsync(new(2), () => new(1), _ => { attempts++; return true; },
                () => true, () => Task.CompletedTask);
            Assert.AreEqual(FocusHelper.ActivationResult.Refused, result);
            Assert.AreEqual(2, attempts);
        }

        [TestMethod]
        public async Task SlowActivationCanSucceedOnTheFinalCheck()
        {
            IntPtr current = new(1), target = new(2);
            int checks = 0, attempts = 0;
            var result = await FocusHelper.ActivateTabAsync(target, () =>
            {
                if (++checks == FocusHelper.ActivationCheckCount)
                    current = target;
                return current;
            }, _ => { attempts++; return true; }, () => true, () => Task.CompletedTask);

            Assert.AreEqual(FocusHelper.ActivationResult.Activated, result);
            Assert.AreEqual(FocusHelper.ActivationCheckCount, checks);
            Assert.AreEqual(2, attempts);
        }

        [TestMethod]
        public async Task PersistentRefusalUsesTheBoundedNumberOfChecks()
        {
            int checks = 0;
            var result = await FocusHelper.ActivateTabAsync(new(2), () => { checks++; return new(1); },
                _ => true, () => true, () => Task.CompletedTask);

            Assert.AreEqual(FocusHelper.ActivationResult.Refused, result);
            Assert.AreEqual(FocusHelper.ActivationCheckCount + 1, checks); // Initial foreground plus verification checks.
        }

        [TestMethod]
        public async Task UnrelatedForegroundChangeCancelsWithoutAnotherActivationAttempt()
        {
            IntPtr current = new(1);
            int attempts = 0;
            var result = await FocusHelper.ActivateTabAsync(new(2), () => current,
                _ => { attempts++; return true; }, () => true, () =>
                {
                    current = new(3);
                    return Task.CompletedTask;
                });

            Assert.AreEqual(FocusHelper.ActivationResult.Superseded, result);
            Assert.AreEqual(1, attempts);
        }
    }
}
