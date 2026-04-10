using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Xunit;
using OrdersManager.Application.DTOs;

namespace OrdersManager.Tests;

public class ValidatorsTests
{
    [Fact]
    public void OrderDto_Fails_ForEmptyClientName()
    {
        var dto = new OrderDto { ClientName = "", Amount = 10m };
        var results = new List<ValidationResult>();
        var valid = Validator.TryValidateObject(dto, new ValidationContext(dto), results, true);
        Assert.False(valid);
        Assert.Contains(results, r => r.MemberNames != null && r.ErrorMessage.Contains("ClientName"));
    }

    [Fact]
    public void OrderDto_Fails_ForNonPositiveAmount()
    {
        var dto = new OrderDto { ClientName = "X", Amount = 0m };
        var results = new List<ValidationResult>();
        var valid = Validator.TryValidateObject(dto, new ValidationContext(dto), results, true);
        Assert.False(valid);
        Assert.Contains(results, r => r.ErrorMessage.Contains("Amount"));
    }
}
