using FluentValidation.TestHelper;
using RiyaEBMS.DTO;
using RiyaEBMS.Repos.Validators.Office;
using Xunit;

namespace RiyaEBMS.Tests
{
    public class OfficeValidationTests
    {
        [Fact]
        public void CreateOfficeRequestDtoValidator_Should_Fail_When_DataIsMissing()
        {
            var validator = new CreateOfficeRequestDtoValidator();
            var request = new ERP.CreateOfficeRequestDto();

            var result = validator.Validate(request);

            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, e => e.PropertyName == nameof(request.EntityId));
            Assert.Contains(result.Errors, e => e.PropertyName == nameof(request.OfficeName));
            Assert.Contains(result.Errors, e => e.PropertyName == nameof(request.OfficeShortName));
        }

        [Fact]
        public void UpdateOfficeRequestDtoValidator_Should_Fail_When_IdIsInvalid()
        {
            var validator = new UpdateOfficeRequestDtoValidator();
            var request = new ERP.UpdateOfficeRequestDto
            {
                OfficeId = 0,
                OfficeName = "A",
                OfficeShortName = "B"
            };

            var result = validator.Validate(request);

            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, e => e.PropertyName == nameof(request.OfficeId));
            Assert.Contains(result.Errors, e => e.PropertyName == nameof(request.OfficeName));
            Assert.Contains(result.Errors, e => e.PropertyName == nameof(request.OfficeShortName));
        }

        [Fact]
        public void CreateOfficeRequestDtoValidator_Should_Pass_When_DataIsValid()
        {
            var validator = new CreateOfficeRequestDtoValidator();
            var request = new ERP.CreateOfficeRequestDto
            {
                EntityId = 1,
                OfficeName = "Main Office",
                OfficeShortName = "Main",
                Description = "Headquarters"
            };

            var result = validator.Validate(request);

            Assert.True(result.IsValid);
        }
    }
}

