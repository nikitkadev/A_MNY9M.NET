using Discord;

using A_MNY9M.Integration.Constants;
using A_MNY9M.Integration.Common.Enums;

namespace A_MNY9M.Integration.Discord.Commands.Builders;

public static class PublishAnchorMessagesCommandBuilder
{
    public static SlashCommandProperties Build()
    {
        var anchorMessageOption = new SlashCommandOptionBuilder()
            .WithName(DiscordCommandOptionNames.AnchorMessageTypes)
            .WithDescription(DiscordCommandOptionDescriptions.AnchorMessageTypes)
            .WithRequired(true)
            .WithType(ApplicationCommandOptionType.Integer);

        foreach (var type in Enum.GetValues<AnchorMessageType>())
        {
            anchorMessageOption.AddChoice(
                name: type.ToString(),
                value: (int)type);
        }

        return new SlashCommandBuilder()
            .WithName(DiscordCommandNames.PublishAnchorMessages)
            .WithDescription(DiscordCommandDescriptions.PublishAnchorMessages)
            .AddOption(
                new SlashCommandOptionBuilder()
                    .WithName(DiscordCommandOptionNames.TargetChannel)
                    .WithDescription(DiscordCommandOptionDescriptions.TargetChannel)
                    .WithRequired(true)
                    .WithType(ApplicationCommandOptionType.Channel)
                    .AddChannelType(ChannelType.Text))
            .AddOption(anchorMessageOption)
            .Build();
    }
}