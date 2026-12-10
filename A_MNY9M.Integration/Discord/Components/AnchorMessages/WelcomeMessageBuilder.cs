using Discord;

namespace A_MNY9M.Integration.Discord.Components.AnchorMessages;

public static class WelcomeMessageBuilder
{
    public static MessageComponent Build()
    {
        return new ComponentBuilderV2()
            .WithContainer(container =>
            {
                container.WithTextDisplay(
                    """
                    -# M L K　/　00
                    ## Приветствие
                    """);
                
                container.WithTextDisplay(
                    """
                    Привет всем и каждому !

                    **Malenkie** — это уютный уголок для друзей и их друзей.
                    Ниже вы можете ознакомиться с вашими возможностями на этом сервере.
                    """);

                container.WithSeparator(SeparatorSpacingSize.Large);

                container.WithTextDisplay(
                    "-# M L K　/　WELCOME");
            })
            .Build();
    }
}