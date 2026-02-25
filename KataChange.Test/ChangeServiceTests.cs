
using Xunit;
using KataChange.Api.Services;
namespace KataChange.Test
{
    public class ChangeServiceTests
    {
        [Fact]
        public void Should_Return_Valid_Change_For_53_With_2_5_10_20_50()
        {
            var res = ChangeService.MakeChange(47, 100, new[] { 2, 5, 10, 20, 50 });

            Assert.True(res.Success);
            Assert.Equal(2, res.Breakdown![20]);
            Assert.Equal(1, res.Breakdown![5]);
            Assert.Equal(4, res.Breakdown![2]);
        }

        [Fact]
        public void Should_Fail_When_Impossible()
        {
            var res = ChangeService.MakeChange(47, 100, new[] { 5, 10, 20, 50 });
            Assert.False(res.Success);
        }

        [Fact]
        public void Should_Fail_When_Paid_Is_Less_Than_Price()
        {
            var res = ChangeService.MakeChange(60, 50, new[] { 1, 2, 5 });
            Assert.False(res.Success);
        }

        [Fact]
        public void Should_Return_No_Change_When_Exact()
        {
            var res = ChangeService.MakeChange(50, 50, new[] { 1, 2, 5 });
            Assert.True(res.Success);
            Assert.Empty(res.Breakdown!);
        }
    }
}
