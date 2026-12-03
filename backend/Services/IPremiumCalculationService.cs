using SoteriaSecondHandCalculator.Api.Models;

namespace SoteriaSecondHandCalculator.Api.Services;

public interface IPremiumCalculationService
{
    PremiumResponse Calculate(PremiumRequest request);
}
