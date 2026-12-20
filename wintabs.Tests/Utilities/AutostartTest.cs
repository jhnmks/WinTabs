using System;
using System.Collections.Generic;
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using wintabs.Utilities;

namespace wintabs.Tests.Utilities
{
    [TestClass]
    public class AutostartTest
    {
        [TestMethod]
        public async Task SuccessfulUpdateReturnsAuthoritativeState()
        {
            bool state = false;
            var coordinator = new AutostartUpdateCoordinator(enabled =>
            {
                state = enabled;
                return Task.CompletedTask;
            }, () => state);

            var result = await coordinator.RequestAsync(true);

            Assert.IsTrue(result.IsCurrent);
            Assert.AreEqual(true, result.IsEnabled);
            Assert.IsNull(result.Error);
        }

        [TestMethod]
        public async Task FailedUpdateStillReturnsAuthoritativeState()
        {
            var coordinator = new AutostartUpdateCoordinator(
                _ => Task.FromException(new UnauthorizedAccessException()), () => false);

            var result = await coordinator.RequestAsync(true);

            Assert.IsTrue(result.IsCurrent);
            Assert.AreEqual(false, result.IsEnabled);
            Assert.IsInstanceOfType<UnauthorizedAccessException>(result.Error);
        }

        [TestMethod]
        public async Task RapidRequestsAreSerializedAndLastRequestWins()
        {
            bool state = false;
            var calls = new List<bool>();
            var firstStarted = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            var releaseFirst = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            var coordinator = new AutostartUpdateCoordinator(async enabled =>
            {
                calls.Add(enabled);
                if (enabled)
                {
                    firstStarted.SetResult();
                    await releaseFirst.Task;
                }
                state = enabled;
            }, () => state);

            var first = coordinator.RequestAsync(true);
            await firstStarted.Task;
            var second = coordinator.RequestAsync(false);
            releaseFirst.SetResult();

            var firstResult = await first;
            var secondResult = await second;

            Assert.IsFalse(firstResult.IsCurrent);
            Assert.IsTrue(secondResult.IsCurrent);
            Assert.AreEqual(false, secondResult.IsEnabled);
            CollectionAssert.AreEqual(new[] { true, false }, calls);
        }
    }
}
