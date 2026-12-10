using Discord.WebSocket;

using A_MNY9M.Core.Common.Result;
using A_MNY9M.Integration.Services;
using A_MNY9M.Integration.Common.Enums;

namespace A_MNY9M.Integration.Discord.Commands.Handlers;

public sealed class PublishAnchorMessagesCommandHandler(
    AnchorMessageResolver anchorMessageResolver
)
{
    public async Task<Result> HandleAsync(
        AnchorMessageType messageType,
        SocketTextChannel targetChannel)
    {
        var result = await anchorMessageResolver.Resolve(messageType);
        await targetChannel.SendMessageAsync(components: result.Value);
        return Result.Success("Сообщения успешно отправлены");
    }
}