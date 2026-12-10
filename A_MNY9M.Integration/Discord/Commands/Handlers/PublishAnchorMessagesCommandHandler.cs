using Discord.WebSocket;

using A_MNY9M.Core.Common.Result;
using A_MNY9M.Integration.Services;
using A_MNY9M.Integration.Common.Enums;

namespace A_MNY9M.Integration.Discord.Commands.Handlers;

public sealed class PublishAnchorMessagesCommandHandler
{
    public async Task<Result> HandleAsync(
        AnchorMessageType messageType,
        SocketTextChannel targetChannel)
    {
        var component = AnchorMessageResolver.Resolve(messageType);
        await targetChannel.SendMessageAsync(components: component);
        return Result.Success("Сообщения успешно отправлены");
    }
}