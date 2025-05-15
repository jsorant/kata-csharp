using FluentAssertions;

namespace NUnitTests;

public abstract class PaginationSevenTest
{
    public class OnMoreThanSevenPagesAndRequestingAPageInTheMiddle
    {
        [Test]
        public void ShouldDisplayPage5Of9()
        {
            var pagination = PaginationSeven.Pagination(5, 9);

            pagination.Should().Be("1 ... 4 (5) 6 ... 9");
        }
    }

    public class OnSevenPagesMax
    {
        public void ShouldDisplayPageTwoOfFive()
        {
            var pagination = PaginationSeven.Pagination(2, 5);

            pagination.Should().Be("1 (2) 3 4 5");
        }

        [Test]
        public void ShouldDisplayPageTwoOfSeven()
        {
            var pagination = PaginationSeven.Pagination(2, 7);

            pagination.Should().Be("1 (2) 3 4 5 6 7");
        }
    }

    public class OnFirstPages
    {
        [Test]
        public void ShouldDisplayPage1Of9()
        {
            var pagination = PaginationSeven.Pagination(1, 9);

            pagination.Should().Be("(1) 2 3 4 5 ... 9");
        }


        [Test]
        public void ShouldDisplayPage2Of9()
        {
            var pagination = PaginationSeven.Pagination(2, 9);

            pagination.Should().Be("1 (2) 3 4 5 ... 9");
        }

        [Test]
        public void ShouldDisplayPage4Of9()
        {
            var pagination = PaginationSeven.Pagination(4, 9);

            pagination.Should().Be("1 2 3 (4) 5 ... 9");
        }
    }


    public class OnLastPages
    {
        [Test]
        public void ShouldDisplayPage9Of9()
        {
            var pagination = PaginationSeven.Pagination(9, 9);

            pagination.Should().Be("1 ... 5 6 7 8 (9)");
        }

        [Test]
        public void ShouldDisplayPage7Of9()
        {
            var pagination = PaginationSeven.Pagination(7, 9);

            pagination.Should().Be("1 ... 5 6 (7) 8 9");
        }

        [Test]
        public void ShouldDisplayPage6Of9()
        {
            var pagination = PaginationSeven.Pagination(6, 9);

            pagination.Should().Be("1 ... 5 (6) 7 8 9");
        }

        [Test]
        public void ShouldDisplayPage7Of10()
        {
            var pagination = PaginationSeven.Pagination(7, 10);

            pagination.Should().Be("1 ... 6 (7) 8 9 10");
        }
    }
}