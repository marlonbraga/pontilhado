using StickyNotions.Domain.Documents;
using StickyNotions.Domain.Editing;

namespace StickyNotions.Domain.Tests;

public class TypingRulesTests
{
    [Theory] // F05-01 a F05-06
    [InlineData("-> ", "→ ")]
    [InlineData("<- ", "← ")]
    [InlineData("<-> ", "↔ ")]
    [InlineData("=> ", "⇒ ")]
    [InlineData(">= ", "≥ ")]
    [InlineData("<= ", "≤ ")]
    [InlineData("!= ", "≠ ")]
    [InlineData("-- ", "— ")]
    [InlineData("casa -> trabalho", "casa → trabalho")]
    [InlineData("a->", "a->")]
    [InlineData("a --> b", "a --> b")]
    public void Symbols_are_replaced_when_space_is_typed(string typed, string expected)
    {
        var session = Editor.Typing(typed);

        Assert.Equal([$"Text:{expected}"], session.Dump());
        Assert.Equal(expected.Length, session.State.Selection.Focus.Offset);
    }

    [Theory] // F05-10 a F05-15
    [InlineData("- ", BlockType.BulletedList)]
    [InlineData("* ", BlockType.BulletedList)]
    [InlineData("+ ", BlockType.BulletedList)]
    [InlineData("1. ", BlockType.NumberedList)]
    [InlineData("7. ", BlockType.NumberedList)]
    [InlineData("a. ", BlockType.NumberedList)]
    [InlineData("i. ", BlockType.NumberedList)]
    [InlineData("[] ", BlockType.ToDo)]
    [InlineData("[ ] ", BlockType.ToDo)]
    [InlineData("[x] ", BlockType.ToDo)]
    [InlineData("# ", BlockType.Heading1)]
    [InlineData("## ", BlockType.Heading2)]
    [InlineData("### ", BlockType.Heading3)]
    [InlineData("> ", BlockType.Toggle)]
    [InlineData("\" ", BlockType.Quote)]
    public void Prefixes_convert_the_block(string typed, BlockType expected)
    {
        var session = Editor.Typing(typed + "olá");

        Assert.Equal([$"{expected}:olá"], session.Dump());
        Assert.Equal(typed == "[x] ", session.Block().IsChecked);
    }

    [Fact]
    public void Prefix_keeps_the_text_after_the_caret()
    {
        var session = Editor.With(Block.Of(BlockType.Text, "comprar pão")).CaretAt(0, 0);

        session.Type("[] ");

        Assert.Equal(["ToDo:comprar pão"], session.Dump());
        Assert.Equal(TextSelection.At(0, 0), session.State.Selection);
    }

    [Theory]
    [InlineData("texto - ")]
    [InlineData("2026. ")]
    [InlineData("b. ")]
    public void Prefix_only_counts_at_the_start_and_in_a_known_form(string typed) =>
        Assert.Equal([$"Text:{typed}"], Editor.Typing(typed).Dump());

    [Fact]
    public void Heading_is_not_lost_to_a_number_prefix() =>
        Assert.Equal(["Heading1:1. Introdução"], Editor.Typing("# 1. Introdução").Dump());

    [Fact] // F05-16
    public void Three_backticks_open_a_code_block() =>
        Assert.Equal(["Code:var x = 1;"], Editor.Typing("```var x = 1;").Dump());

    [Fact] // F05-17
    public void Three_hyphens_insert_a_divider_and_move_the_caret_below()
    {
        var session = Editor.With(Block.Of(BlockType.Text, "resto")).CaretAt(0, 0);

        session.Type("---");

        Assert.Equal(["Divider:", "Text:resto"], session.Dump());
        Assert.Equal(TextSelection.At(1, 0), session.State.Selection);
    }

    [Theory] // F05-20 a F05-24
    [InlineData("**forte**", "forte", InlineStyle.Bold)]
    [InlineData("*leve*", "leve", InlineStyle.Italic)]
    [InlineData("_leve_", "leve", InlineStyle.Italic)]
    [InlineData("`código`", "código", InlineStyle.Code)]
    [InlineData("~fora~", "fora", InlineStyle.Strikethrough)]
    [InlineData("~~fora~~", "fora", InlineStyle.Strikethrough)]
    public void Markers_format_the_text_between_them(string typed, string content, InlineStyle style)
    {
        var session = Editor.Typing($"a {typed} b");

        Assert.Equal([$"Text:a {content} b"], session.Dump());
        Assert.Equal(style, session.StyleOf(content));
        Assert.Equal(InlineStyle.None, session.StyleOf(" b"));
    }

    [Fact]
    public void Markers_can_be_nested()
    {
        var session = Editor.Typing("**um *dois***");

        Assert.Equal("um dois", session.Block().Text.PlainText);
        Assert.Equal(InlineStyle.Bold | InlineStyle.Italic, session.StyleOf("dois"));
    }

    [Theory] // F05-25
    [InlineData("**")]
    [InlineData("a * b * c")]
    [InlineData("2 * 3*")]
    [InlineData("nome_do_arquivo_x")]
    [InlineData("a ** b**")]
    public void Invalid_pairs_stay_literal(string typed)
    {
        var session = Editor.Typing(typed);

        Assert.Equal(typed, session.Block().Text.PlainText);
        Assert.Equal(TextFormat.Plain, Assert.Single(session.Block().Text.Spans).Format);
    }

    [Fact] // F05-26
    public void Nothing_converts_inside_code()
    {
        Assert.Equal(["Code:- a -> *b* "], Editor.Typing("```- a -> *b* ").Dump());

        var inline = Editor.Blank();
        inline.Execute(state => StyleCommands.Toggle(state, InlineStyle.Code));
        inline.Type("a -> *b* ");
        Assert.Equal("a -> *b* ", inline.Block().Text.PlainText);
    }

    [Theory] // F05-27
    [InlineData("-> ")]
    [InlineData("- ")]
    [InlineData("**a**")]
    [InlineData("---")]
    public void Undo_right_after_a_conversion_restores_the_typed_characters(string typed)
    {
        var session = Editor.Typing(typed);

        session.Undo();

        Assert.Equal([$"Text:{typed}"], session.Dump());
        Assert.Equal(typed.Length, session.State.Selection.Focus.Offset);
    }
}
