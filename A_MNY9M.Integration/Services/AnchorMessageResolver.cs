using Discord;
using Discord.WebSocket;

using A_MNY9M.Integration.Common.Enums;
using A_MNY9M.Integration.Discord.Components.AnchorMessages;
using Microsoft.Extensions.Options;
using A_MNY9M.Core.Common.Result;
using A_MNY9M.Integration.Constants;

namespace A_MNY9M.Integration.Services;

public sealed class AnchorMessageResolver(
    DiscordSocketClient socketClient
)
{
    public async Task<Result<MessageComponent>> Resolve(
        AnchorMessageType messageType)
    {
        switch (messageType)
        {
            case AnchorMessageType.Welcome:
                return Result<MessageComponent>.Success(
                    WelcomeMessageBuilder.Build(),
                    "");

            case AnchorMessageType.VoiceRoom:
                var guild = socketClient.GetGuild(1495066590465626312); //TODO: убрать в конфигурацию

                var commands = await guild.GetApplicationCommandsAsync();

                var setLobbyCommandId = commands.FirstOrDefault(
                    x => x.Name == DiscordCommandNames.SetAutoVoiceChannelSettings)?.Id;

                if (setLobbyCommandId is not ulong commandId)
                {
                    return Result<MessageComponent>.Fail("", new CustomError(
                        Core.Common.Enums.CustomErrorType.Internal,
                        "",
                        ""));
                }

                return Result<MessageComponent>.Success(
                    VoiceRoomMesssageBuilder.Build(commandId), 
                    "");

            default:
                throw new Exception();
        }
    }
}