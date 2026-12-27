namespace Be.Vlaanderen.Basisregisters.AspNetCore.Mvc.Formatters.Json.Tests
{
    using System;
    using System.Collections.Generic;
    using FluentAssertions;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;
    using NodaTime;
    using Xunit;

    public class WhenConfiguringTheDefaultApiSettings
    {
        [Fact]
        public void ThenTheSuppliedSettingsAreConfiguredInPlace()
        {
            var settings = new JsonSerializerSettings
            {
                DateFormatHandling = DateFormatHandling.MicrosoftDateFormat,
                DateTimeZoneHandling = DateTimeZoneHandling.Local,
                NullValueHandling = NullValueHandling.Ignore
            };

            var result = settings.ConfigureDefaultForApi();

            result.Should().BeSameAs(settings);
            result.DateFormatHandling.Should().Be(DateFormatHandling.IsoDateFormat);
            result.DateTimeZoneHandling.Should().Be(DateTimeZoneHandling.RoundtripKind);
            result.NullValueHandling.Should().Be(NullValueHandling.Ignore);
        }

        [Fact]
        public void ThenPropertyNamesDictionaryKeysAndEnumValuesAreCamelCased()
        {
            var settings = new JsonSerializerSettings().ConfigureDefaultForApi();
            var model = new
            {
                OpeningHours = new Dictionary<string, DayOfWeek> { ["FirstDay"] = DayOfWeek.Monday }
            };

            var result = JObject.Parse(JsonConvert.SerializeObject(model, settings));

            var firstDay = result["openingHours"]?["firstDay"]?.Value<string>();
            firstDay.Should().Be("monday");
        }

        [Fact]
        public void ThenIncomingStringsAreTrimmed()
        {
            var settings = new JsonSerializerSettings().ConfigureDefaultForApi();

            var result = JsonConvert.DeserializeObject<string>("\"  Main Street  \"", settings);

            result.Should().Be("Main Street");
        }

        [Fact]
        public void ThenUtcDatesKeepTheirKindOnRoundTrip()
        {
            var settings = new JsonSerializerSettings().ConfigureDefaultForApi();
            var date = new DateTime(2024, 2, 29, 23, 59, 59, DateTimeKind.Utc);

            var json = JsonConvert.SerializeObject(date, settings);
            var result = JsonConvert.DeserializeObject<DateTime>(json, settings);

            json.Should().Be("\"2024-02-29T23:59:59Z\"");
            result.Should().Be(date);
            result.Kind.Should().Be(DateTimeKind.Utc);
        }

        [Fact]
        public void ThenIntervalsUseTheIsoRepresentationInBothDirections()
        {
            var settings = new JsonSerializerSettings().ConfigureDefaultForApi();
            var start = Instant.FromUtc(2024, 2, 29, 23, 0);
            var interval = new Interval(start, start + Duration.FromHours(1));

            var json = JsonConvert.SerializeObject(interval, settings);

            json.Should().Be("\"2024-02-29T23:00:00Z/2024-03-01T00:00:00Z\"");
            JsonConvert.DeserializeObject<Interval>(json, settings).Should().Be(interval);
        }
    }
}
