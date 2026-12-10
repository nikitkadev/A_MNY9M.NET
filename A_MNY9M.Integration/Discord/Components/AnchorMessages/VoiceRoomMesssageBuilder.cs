using Discord;

namespace A_MNY9M.Integration.Discord.Components.AnchorMessages;

public static class VoiceRoomMesssageBuilder
{
    public static MessageComponent Build(ulong commandId)
    {
        var builder = new ComponentBuilderV2()
            .WithContainer(container =>
            {
                container.WithTextDisplay(
                    """
                    -# M L K　/　01
                    ## Личная комната
                    """);

                container.WithTextDisplay(
                    $"""
                    Настрой свою личную голосовую комнату с помощью команды </set-autolobby-settings:{commandId}>.

                    Настройки автоматически применяются при создании комнаты.
                    """);

                container.WithSeparator(SeparatorSpacingSize.Large);

                container.WithTextDisplay("""
                -# M L K　/　VOICE ROOM
                """);
            });

        return builder.Build();
    }
}