using NUnit.Framework;
using lab_1_sem_11;

namespace lab_1_sem_11.Tests;

public class ItemStackTests
{
    [Test]
    public void Plus_SameItem_SumsCounts()
    {
        ItemStack result = new ItemStack("Камень", 25) + new ItemStack("Камень", 40);
        Assert.That(result, Is.EqualTo(new ItemStack("Камень", 65)));
    }

    [Test]
    public void Plus_DifferentItems_Throws()
    {
        Assert.Throws<InvalidOperationException>(() =>
        {
            ItemStack _ = new ItemStack("Камень", 1) + new ItemStack("Факел", 1);
        });
    }

    [Test]
    public void Minus_Number_DecreasesCount()
    {
        ItemStack result = new ItemStack("Факел", 40) - 15;
        Assert.That(result.Count, Is.EqualTo(25));
    }

    [Test]
    public void Minus_TooMuch_Throws()
    {
        Assert.Throws<InvalidOperationException>(() =>
        {
            ItemStack _ = new ItemStack("Факел", 10) - 10;
        });
    }

    [Test]
    public void Minus_Stack_DecreasesCount()
    {
        ItemStack result = new ItemStack("Факел", 40) - new ItemStack("Факел", 5);
        Assert.That(result.Count, Is.EqualTo(35));
    }

    [Test]
    public void Equality_Works()
    {
        Assert.That(new ItemStack("Камень", 5) == new ItemStack("Камень", 5), Is.True);
        Assert.That(new ItemStack("Камень", 5) != new ItemStack("Камень", 6), Is.True);
        Assert.That(new ItemStack("Камень", 5) != new ItemStack("Факел", 5), Is.True);
    }

    [Test]
    public void Comparison_DifferentItems_Throws()
    {
        Assert.Throws<InvalidOperationException>(() =>
        {
            bool _ = new ItemStack("Камень", 5) < new ItemStack("Факел", 6);
        });
    }

    [Test]
    public void Comparison_SameItem_Works()
    {
        Assert.That(new ItemStack("Камень", 5) < new ItemStack("Камень", 6), Is.True);
        Assert.That(new ItemStack("Камень", 7) > new ItemStack("Камень", 6), Is.True);
    }

    [Test]
    public void Split_EvenParts()
    {
        List<ItemStack> parts = new ItemStack("Факел", 100).Split(4);
        Assert.That(parts, Is.EqualTo(new[]
        {
            new ItemStack("Факел", 25),
            new ItemStack("Факел", 25),
            new ItemStack("Факел", 25),
            new ItemStack("Факел", 25)
        }));
    }

    [Test]
    public void Split_WithRemainder_GoesToFirst()
    {
        List<ItemStack> parts = new ItemStack("Камень", 10).Split(3);
        Assert.That(parts.Select(p => p.Count), Is.EqualTo(new[] { 4, 3, 3 }));
    }

    [Test]
    public void Split_InvalidParts_Throws()
    {
        ItemStack stack = new ItemStack("Камень", 3);
        Assert.Throws<ArgumentException>(() => stack.Split(0));
        Assert.Throws<InvalidOperationException>(() => stack.Split(4));
    }

    [Test]
    public void SplitWithOverflow_ExceedsLimit()
    {
        List<ItemStack> result = new ItemStack("Камень", 700).SplitWithOverflow(new ItemStack("Камень", 500));
        Assert.That(result.Select(s => s.Count), Is.EqualTo(new[] { 999, 201 }));
    }

    [Test]
    public void SplitWithOverflow_WithinLimit_SingleStack()
    {
        List<ItemStack> result = new ItemStack("Факел", 40).SplitWithOverflow(new ItemStack("Факел", 50));
        Assert.That(result, Has.Count.EqualTo(1));
        Assert.That(result[0].Count, Is.EqualTo(90));
    }

    [Test]
    public void SplitWithOverflow_TorchLimit()
    {
        List<ItemStack> result = new ItemStack("Факел", 999).SplitWithOverflow(new ItemStack("Факел", 999));
        Assert.That(result.Select(s => s.Count), Is.EqualTo(new[] { 999, 999 }));
    }

    [Test]
    public void SplitWithOverflow_DifferentItems_Throws()
    {
        Assert.Throws<InvalidOperationException>(() =>
            new ItemStack("Камень", 1).SplitWithOverflow(new ItemStack("Факел", 1)));
    }

    [Test]
    public void ToString_FormatsStack()
    {
        Assert.That(new ItemStack("Камень", 65).ToString(), Is.EqualTo("Камень x65"));
    }

    [Test]
    public void Constructor_InvalidArguments_Throws()
    {
        Assert.Throws<ArgumentException>(() => new ItemStack("", 5));
        Assert.Throws<ArgumentException>(() => new ItemStack("Камень", 0));
    }
}