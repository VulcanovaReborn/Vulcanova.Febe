using Microsoft.AspNetCore.Mvc;
using Vulcanova.Uonet.Api;
using Vulcanova.Uonet.Api.Auth;

namespace Vulcanova.Febe.Controllers;

[Route("febe/api/mobile/register")]
public class RegistrationController : Controller
{
    private static readonly Guid UnitSchoolTopic = Guid.Parse("76c2ab35-5a38-4c14-a970-709d2122645a");
    private static readonly Guid ConstituentSchoolTopic = Guid.Parse("2a99b2a4-f1be-45a2-b628-460f95e9b498");

    [HttpPost("new")]
    public ApiResponse<RegisterClientResponse> RegisterClient()
    {
        return ApiResponseFactory.Ok(
            new RegisterClientResponse
            {
                LoginId = 1234,
                RestURL = $"{Request.Scheme}://{Request.Host}/febe",
                UserLogin = "jan.kowalski@example.com",
                UserName = "jan.kowalski@example.com"
            }, nameof(RegisterClientResponse));
    }

    [HttpGet("hebe")]
    [HttpGet("/febe/05LO/api/mobile/register/hebe")]
    public ApiResponse<AccountPayload[]> RegisterHebe()
    {
        var schoolYear = Data.Common.GetCurrentSchoolYear();

        return ApiResponseFactory.Ok(
            new[]
            {
                new AccountPayload
                {
                    Capabilities = new[]
                    {
                        AccountCapabilities.AddressBookPupil,
                        AccountCapabilities.Meetings,
                        AccountCapabilities.Regular,
                        AccountCapabilities.GradesAverageEnabled
                    },
                    ClassDisplay = "4XD",
                    ConstituentUnit = new ConstituentUnit
                    {
                        Address = "ul. Vulcanova 2, 00-000 Vulcanovo",
                        Id = 1,
                        Name = "V Liceum Ogólnokształcące",
                        Patron = "Aplikacja Vulcanova",
                        SchoolTopic = ConstituentSchoolTopic,
                        Short = "05LO"
                    },
                    Constraints = new Constraints
                    {
                        AbsenceDaysBefore = null,
                        AbsenceHoursBefore = null
                    },
                    Context = "TBD",
                    Educators = new[]
                    {
                        new Educator
                        {
                            Id = "e-2137",
                            Initials = "TP",
                            LoginId = 2,
                            Name = "Tomasz",
                            Surname = "Problem",
                            Roles = new[]
                            {
                                new Role
                                {
                                    Address = "Tomasz Problem [TP] - wychowawca 4XD (05LO)",
                                    AddressHash = "b474e57096fe977edb8de3ff5338955d840a02e0",
                                    ClassSymbol = "4XD (05LO)",
                                    ConstituentUnitSymbol = "05LO",
                                    Initials = "TP",
                                    Name = "Tomasz",
                                    RoleName = "Wychowawca",
                                    RoleOrder = 0,
                                    Surname = "Problem",
                                    UnitSymbol = null
                                }
                            }
                        }
                    },
                    FullSync = false,
                    InfoDisplay = "05LO – 4XD",
                    Journal = new Journal
                    {
                        Id = 1,
                        YearStart = ToYearEnd(schoolYear.YearStart),
                        YearEnd = ToYearEnd(schoolYear.YearEnd),
                        PupilNumber = 33
                    },
                    Login = new Login
                    {
                        DisplayName = "Jan Kowalski",
                        FirstName = "Jan",
                        Id = 1234,
                        LoginRole = "Uczen",
                        SecondName = "",
                        Surname = "Kowalski",
                        Value = "jan.kowalski@example.com"
                    },
                    Partition = "febe-05LO",
                    Periods = new[]
                    {
                        new Period
                        {
                            Capabilities = Array.Empty<object>(),
                            Current = schoolYear.CurrentPeriodId == 1,
                            End = ToYearEnd(schoolYear.FirstPeriodEnd),
                            Id = 1,
                            Last = false,
                            Level = 4,
                            Number = 1,
                            Start = ToYearEnd(schoolYear.YearStart)
                        },
                        new Period
                        {
                            Capabilities = Array.Empty<object>(),
                            Current = schoolYear.CurrentPeriodId == 2,
                            End = ToYearEnd(schoolYear.YearEnd),
                            Id = 2,
                            Last = true,
                            Level = 4,
                            Number = 2,
                            Start = ToYearEnd(schoolYear.SecondPeriodStart)
                        }
                    },
                    Policies = new Policies
                    {
                        AccessDeclaration = null,
                        Cookie = null,
                        InfoEnclosure = null,
                        Privacy = null
                    },
                    Pupil = new Pupil
                    {
                        FirstName = "Jan",
                        Id = 1,
                        LoginId = 1234,
                        LoginValue = "jan.kowalski@example.com",
                        SecondName = "",
                        Sex = true,
                        Surname = "Kowalski"
                    },
                    SenderEntry = new SenderEntry
                    {
                        Address = "Kowalski Jan  - uczeń 4XD (05LO)",
                        AddressHash = "bac078ae39750c0cb888f602da03bbcec88880ae",
                        Initials = "JK",
                        LoginId = 1234
                    },
                    State = 0,
                    TopLevelPartition = "febe",
                    Unit = new Unit
                    {
                        Address = "ul. Vulcanova 2, 00-000 Vulcanovo",
                        DisplayName = "V Liceum Ogólnokształcące",
                        Id = 1,
                        Name = "V Liceum Ogólnokształcące",
                        Patron = "Aplikacja Vulcanova",
                        RestUrl = new Uri($"{Request.Scheme}://{Request.Host}/febe/05LO/api"),
                        SchoolTopic = UnitSchoolTopic,
                        Short = "05LO",
                        Symbol = "05LO"
                    }
                }
            }, ApiResponseFactory.EnvelopeTypeIEnumerable);
    }

    private static YearEnd ToYearEnd(DateTime date) => new()
    {
        DateDisplay = date.ToString("dd.MM.yyyy"),
        Timestamp = new DateTimeOffset(DateTime.SpecifyKind(date.Date, DateTimeKind.Utc)).ToUnixTimeMilliseconds()
    };
}
