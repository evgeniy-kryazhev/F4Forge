using F4Forge.Actors;
using F4Forge.Forms;
using F4Forge.Quests;

namespace F4Forge.Tests;

public sealed class FormTests
{
    [Fact]
    public void TypedLookupChecksTheRecordTypeBeforeWrapping()
    {
        const int perkType = 0x5F;
        var perk = Assert.IsType<Perk>(GameForm.Match<Perk>(0x1234, perkType));
        Assert.Equal((nint)0x1234, perk.Handle);
        Assert.Null(GameForm.Match<Faction>(0x1234, perkType));
        Assert.Null(GameForm.Match<Perk>(0, perkType));
    }

    [Fact]
    public void QuestLookupAcceptsOnlyLiveQuestForms()
    {
        const int questType = 0x50;
        var quest = Assert.IsType<Quest>(GameForm.Match<Quest>(0x1234, questType));
        Assert.Equal((nint)0x1234, quest.Handle);
        Assert.Null(GameForm.Match<Quest>(0x1234, Perk.FormTypeId));
        Assert.Null(GameForm.Match<Quest>(0, questType));
    }

    [Theory]
    [InlineData("")]
    [InlineData("Invalid\0ID")]
    public void RejectsInvalidEditorIds(string editorId)
    {
        Assert.Throws<ArgumentException>(() => GameForm.FindByEditorId<Perk>(editorId));
    }

    [Theory]
    [InlineData(false, 0xFFFFFFu)]
    [InlineData(true, 0xFFFu)]
    public void LocalIdsCannotSpillIntoTheNextMod(bool light, uint largestId)
    {
        LoadedMod.CheckLocalId(0, light);
        LoadedMod.CheckLocalId(largestId, light);
        Assert.Throws<ArgumentOutOfRangeException>(() => LoadedMod.CheckLocalId(largestId + 1, light));
    }

    [Fact]
    public void DecodesRegularAndLightLoadIndicesIncludingZero()
    {
        Assert.Equal((false, (ushort)0), LoadedMod.DecodeOwner(0x14));
        Assert.Equal((false, (ushort)0xFD), LoadedMod.DecodeOwner(0xFD123456));
        Assert.Equal((true, (ushort)0), LoadedMod.DecodeOwner(0xFE000ABC));
        Assert.Equal((true, (ushort)0x123), LoadedMod.DecodeOwner(0xFE123ABC));
        Assert.Equal((true, (ushort)0xFFF), LoadedMod.DecodeOwner(0xFEFFFFFF));
    }

    [Fact]
    public void ReservedIndicesAndTemporaryFormsNeverReachTheGame()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => LoadedMod.FindRegular(0xFE));
        Assert.Throws<ArgumentOutOfRangeException>(() => LoadedMod.FindRegular(0xFF));
        Assert.Throws<ArgumentOutOfRangeException>(() => LoadedMod.FindLight(0x1000));
        Assert.Null(LoadedMod.FindOwner(0));
        Assert.Null(LoadedMod.FindOwner(0xFF123456));
    }
}
