/*
Copyright (c) FufuLauncher Dev Team. All rights reserved.
Licensed under the MIT License.
*/

namespace FufuLauncher.Services
{
    public class ConstraintService
    {
        public const string ActiveSettingKey = "ConstraintActive";
        public const string ForcedSettingKey = "ConstraintForced";
        public const string PreviousLightweightModeKey = "ConstraintPreviousLightweightMode";
        public const string IgnoreSettingKey = "IgnoreConstraintRestrictions";

        public bool IsRestricted => false;

        public bool IgnoreRestrictions => false;

        public string DialogText => string.Empty;

        public string BlockMessage => string.Empty;

        public Task InitializeAsync() => Task.CompletedTask;

        public void TriggerBackgroundRefresh()
        {
        }

        public Task RefreshAsync() => Task.CompletedTask;

        public Task SetIgnoreRestrictionsAsync(bool value) => Task.CompletedTask;

        public Task<string> GetBlockMessageAsync() => Task.FromResult(string.Empty);
    }
}
