using Discord;

using A_MNY9M.Integration.Common.Enums;
using A_MNY9M.Integration.Discord.Components.AnchorMessages;

namespace A_MNY9M.Integration.Services;

public sealed class AnchorMessageResolver
{
    public static MessageComponent Resolve(AnchorMessageType messageType)
    {
        return messageType switch
        {
            AnchorMessageType.Welcome => WelcomeMessageBuilder.Build(),
            _ => throw new Exception()
        };
    }
}