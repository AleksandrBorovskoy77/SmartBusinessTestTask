using Microsoft.AspNetCore.Mvc;
using Moq;
using SmartBusinessTestTask.Api.Controllers;
using SmartBusinessTestTask.Application.Dtos;
using SmartBusinessTestTask.Application.Interfaces;
using System.Threading.Tasks;

namespace SmartBusinessTestTask.Tests;

public class ContractsControllerTests
{
    private ContractsController _contractsController;
    private Mock<IContractAppService> _appServiceMock;

    [SetUp]
    public void Setup()
    {
        _appServiceMock = new Mock<IContractAppService>();
        _contractsController = new ContractsController(_appServiceMock.Object);
    }

    [Test]
    public async Task GetAll_ReturnsOk_WithContracts()
    {
        // Arrange
        var contracts = new List<GetContractOutputDto>() 
        { 
            new GetContractOutputDto { ProductionFacilityName = "Main Factory A", ProcessEquipmentTypeName = "CNC Machine", EquipmentQuantity = 1 },
            new GetContractOutputDto { ProductionFacilityName = "Auxiliary Plant B", ProcessEquipmentTypeName = "3D Printer", EquipmentQuantity = 2 }
        };
        _appServiceMock.Setup(m => m.GetContractsAsync())
            .ReturnsAsync(contracts);

        // Act
        var result = await _contractsController.GetAll();

        // Assert
        var okResult = result as OkObjectResult;
        Assert.IsNotNull(okResult);
        Assert.That(okResult.Value, Is.EqualTo(contracts));
    }

    [Test]
    public async Task Create_ValidDto_ReturnsCreated()
    {
        // Arrange
        var dto = new AddContractInputDto { ProductionFacilityCode = "F1", ProcessEquipmentTypeCode = "E1", Quantity = 5 };
        var created = new AddContractOutputDto { Id = 123, ProductionFacilityCode = "F1", ProcessEquipmentTypeCode = "E1", EquipmentUnits = 5 };

        _appServiceMock.Setup(s => s.AddContractAsync(dto))
            .ReturnsAsync(created);

        // Act
        var result = await _contractsController.Create(dto);

        // Assert
        var createdResult = result as OkObjectResult;
        Assert.That(createdResult, Is.Not.Null);
        Assert.That(((AddContractOutputDto)createdResult.Value).Id, Is.EqualTo(123));
    }
}
