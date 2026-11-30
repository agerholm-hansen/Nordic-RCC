using FluentAssertions;
using nrcc.main.Services;
using NRCC.ElectricalMarket.ElectricityMarketHandlers;
using NRCC.Main.Models;

namespace NRCC.Main.Test.Services
{
    public class ElectricityMarketDirectorTests
    {
        [Test]
        public void When_both_validation_and_perform_succeeds_the_final_response_state_should_be_valid()
        {
            // arrange
            var handler = new TestHandler();
            handler.Initialize(validateSeceeds: true, performSeceeds: true);
            var director = new ElectricityMarketDirector();

            // act
            var state = director.Execute(handler);

            // assert
            state.IsValid.Should().BeTrue();
            state.ValidationErrorMessage.Should().BeNull();
        }

        [Test]
        public void When_validation_fails_the_execution_will_fail_with_state_isvalid_false_and_error_message()
        {
            // arrange
            var handler = new TestHandler();
            handler.Initialize(validateSeceeds: false, performSeceeds: true);
            var director = new ElectricityMarketDirector();

            // act
            var state = director.Execute(handler);

            // assert
            state.IsValid.Should().BeFalse();
            state.ValidationErrorMessage.Should().Be("Validate failed");
        }

        [Test]
        public void When_perform_fails_the_execution_will_fail_with_state_isvalid_false_and_error_message()
        {
            // arrange
            var handler = new TestHandler();
            handler.Initialize(validateSeceeds: true, performSeceeds: false);
            var director = new ElectricityMarketDirector();

            // act
            var state = director.Execute(handler);

            // assert
            state.IsValid.Should().BeFalse();
            state.ValidationErrorMessage.Should().Be("Perform failed");
        }

        [Test]
        public void For_states_returning_result_where_both_validation_and_perform_succeeds_the_final_response_state_should_be_valid()
        {
            // arrange
            var handler = new TestHandlerWithResult();
            handler.Initialize(validateSeceeds: true, performSeceeds: true);
            var director = new ElectricityMarketDirector();

            // act
            var state = director.Execute(handler);

            // assert
            state.IsValid.Should().BeTrue();
            state.ValidationErrorMessage.Should().BeNull();
            state.ResponseData.Should().NotBeNull();
            state.ResponseData.ResultData.Should().Be("Data available");
        }

        [Test]
        public void For_states_returning_result_where_validation_fails_the_execution_will_fail_with_state_isvalid_false_and_error_message()
        {
            // arrange
            var handler = new TestHandlerWithResult();
            handler.Initialize(validateSeceeds: false, performSeceeds: true);
            var director = new ElectricityMarketDirector();

            // act
            var state = director.Execute(handler);

            // assert
            state.IsValid.Should().BeFalse();
            state.ValidationErrorMessage.Should().Be("Validate failed");
            state.ResponseData.Should().NotBeNull();
        }

        [Test]
        public void For_states_returning_result_where_perform_fails_the_execution_will_fail_with_state_isvalid_false_and_error_message()
        {
            // arrange
            var handler = new TestHandlerWithResult();
            handler.Initialize(validateSeceeds: true, performSeceeds: false);
            var director = new ElectricityMarketDirector();

            // act
            var state = director.Execute(handler);

            // assert
            state.IsValid.Should().BeFalse();
            state.ValidationErrorMessage.Should().Be("Perform failed");
            state.ResponseData.Should().NotBeNull();
        }
    }

    #region Test handler

    internal class TestHandler : IHandler
    {
        private bool _performSeceeds;
        private bool _validateSeceeds;

        public void Initialize(bool validateSeceeds, bool performSeceeds)
        {
            _validateSeceeds = validateSeceeds;
            _performSeceeds = performSeceeds;
        }

        public ResponseState Perform()
        {
            return new ResponseState
            {
                IsValid = _performSeceeds,
                ValidationErrorMessage = _performSeceeds ? null : "Perform failed"
            };
        }

        public ResponseState Validate()
        {
            return new ResponseState
            {
                IsValid = _validateSeceeds,
                ValidationErrorMessage = _validateSeceeds ? null : "Validate failed"
            };
        }
    }

    internal class TestResult
    {
        public string? ResultData { get; set; }
    }

    internal class TestHandlerWithResult : IHandler<ResponseState<TestResult>>
    {
        private bool _performSeceeds;
        private bool _validateSeceeds;

        public void Initialize(bool validateSeceeds, bool performSeceeds)
        {
            _validateSeceeds = validateSeceeds;
            _performSeceeds = performSeceeds;
        }

        public ResponseState<TestResult> Perform()
        {
            return new ResponseState<TestResult>
            {
                IsValid = _performSeceeds,
                ValidationErrorMessage = _performSeceeds ? null : "Perform failed",
                ResponseData = new TestResult
                {
                    ResultData = _performSeceeds ? "Data available" : null
                }
            };
        }

        public ResponseState<TestResult> Validate()
        {
            return new ResponseState<TestResult>
            {
                IsValid = _validateSeceeds,
                ValidationErrorMessage = _validateSeceeds ? null : "Validate failed"
            };
        }
    }

    #endregion Test handlers
}
