using FluentAssertions;
using Microsoft.Extensions.Caching.Memory;
using nrcc.storage.Models;
using nrcc.storage.Services;
using NSubstitute;

namespace nrcc.storage.test.Services.MemoryCaching
{
    public class CreateTests
    {
        [Test]
        public void Creating_with_an_empty_list_should_be_successfull()
        {
            // arrange
            var memoryCacheMock = Substitute.For<IMemoryCacheWrapper>();
            memoryCacheMock.Get(Arg.Any<string>())
                .Returns((List<ElectricalMarketDatapointStorageRecord>?)null);
            memoryCacheMock.Create(Arg.Any<string>());
            memoryCacheMock.Set(Arg.Any<string>(), Arg.Any<List<ElectricalMarketDatapointStorageRecord>>());
            var service = new MemoryStorageService(memoryCacheMock);

            // act
            var state = service.TryCreate("TestA", new List<ElectricalMarketDatapointStorageRecord>());

            // assert
            state.Should().BeTrue();
            memoryCacheMock.Received(1).Get(Arg.Is<string>(a => a == "TestA"));
            memoryCacheMock.Received(1).Create(Arg.Is<string>(a => a == "TestA"));
            memoryCacheMock.Received(1).Set(Arg.Is<string>(a => a == "TestA"), Arg.Is<List<ElectricalMarketDatapointStorageRecord>>(a => a.Count == 0));
        }
    }
}
