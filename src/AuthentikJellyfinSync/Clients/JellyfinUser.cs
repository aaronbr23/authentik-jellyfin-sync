namespace AuthentikJellyfinSync.Clients;

public class JellyfinUser
{
    public required string Id { get; set; }
    public required string Name { get; set; }

    public string? ServerId { get; set; }
    public string? ServerName { get; set; }
    public string? PrimaryImageTag { get; set; }
    public double? PrimaryImageAspectRatio { get; set; }
    public bool? HasPassword { get; set; }
    public bool? HasConfiguredPassword { get; set; }
    public bool? HasConfiguredEasyPassword { get; set; } // veraltet
    public bool? EnableAutoLogin { get; set; }
    public DateTime? LastLoginDate { get; set; }
    public DateTime? LastActivityDate { get; set; }
    public JellyfinUserConfiguration? Configuration { get; set; }
    public JellyfinUserPolicy? Policy { get; set; }
}

public class JellyfinUserConfiguration
{
    public string? AudioLanguagePreference { get; set; }
    public bool? PlayDefaultAudioTrack { get; set; }
    public string? SubtitleLanguagePreference { get; set; }
    public bool? DisplayMissingEpisodes { get; set; }
    public string[]? GroupedFolders { get; set; }
    public string? SubtitleMode { get; set; }
    public bool? DisplayCollectionsView { get; set; }
    public bool? EnableLocalPassword { get; set; }
    public string[]? OrderedViews { get; set; }
    public string[]? LatestItemsExcludes { get; set; }
    public string[]? MyMediaExcludes { get; set; }
    public bool? HidePlayedInLatest { get; set; }
    public bool? RememberAudioSelections { get; set; }
    public bool? RememberSubtitleSelections { get; set; }
    public bool? EnableNextEpisodeAutoPlay { get; set; }
    public string? CastReceiverId { get; set; }
}

public class JellyfinUserPolicy
{
    public bool? IsAdministrator { get; set; }
    public bool? IsHidden { get; set; }
    public bool? IsDisabled { get; set; }
    public bool? EnableCollectionManagement { get; set; }
    public bool? EnableSubtitleManagement { get; set; }
    public bool? EnableLyricManagement { get; set; }
    public int? MaxParentalRating { get; set; }
    public int? MaxParentalSubRating { get; set; }
    public string[]? BlockedTags { get; set; }
    public string[]? AllowedTags { get; set; }
    public bool? EnableUserPreferenceAccess { get; set; }
    public JellyfinAccessSchedule[]? AccessSchedules { get; set; }
    public string[]? BlockUnratedItems { get; set; }
    public bool? EnableRemoteControlOfOtherUsers { get; set; }
    public bool? EnableSharedDeviceControl { get; set; }
    public bool? EnableRemoteAccess { get; set; }
    public bool? EnableLiveTvManagement { get; set; }
    public bool? EnableLiveTvAccess { get; set; }
    public bool? EnableMediaPlayback { get; set; }
    public bool? EnableAudioPlaybackTranscoding { get; set; }
    public bool? EnableVideoPlaybackTranscoding { get; set; }
    public bool? EnablePlaybackRemuxing { get; set; }
    public bool? ForceRemoteSourceTranscoding { get; set; }
    public bool? EnableContentDeletion { get; set; }
    public string[]? EnableContentDeletionFromFolders { get; set; }
    public bool? EnableContentDownloading { get; set; }
    public bool? EnableSyncTranscoding { get; set; }
    public bool? EnableMediaConversion { get; set; }
    public string[]? EnabledDevices { get; set; }
    public bool? EnableAllDevices { get; set; }
    public string[]? EnabledChannels { get; set; }
    public bool? EnableAllChannels { get; set; }
    public string[]? EnabledFolders { get; set; }
    public bool? EnableAllFolders { get; set; }
    public int? InvalidLoginAttemptCount { get; set; }
    public int? LoginAttemptsBeforeLockout { get; set; }
    public int? MaxActiveSessions { get; set; }
    public bool? EnablePublicSharing { get; set; }
    public string[]? BlockedMediaFolders { get; set; }
    public string[]? BlockedChannels { get; set; }
    public int? RemoteClientBitrateLimit { get; set; }
    public string? AuthenticationProviderId { get; set; }
    public string? PasswordResetProviderId { get; set; }
    public string? SyncPlayAccess { get; set; }
}

public class JellyfinAccessSchedule
{
    public int? Id { get; set; }
    public string? UserId { get; set; }
    public string? DayOfWeek { get; set; }
    public double? StartHour { get; set; }
    public double? EndHour { get; set; }
}