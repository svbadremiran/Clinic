using Clinic.Domain.StaffAggregate;
using Clinic.Infrastructure.Repositories.Abstractions;
using Clinic.Infrastructure.Specifications.Staff;
using Clinic.Shared.Abstractions;
using Clinic.Shared.DTOs.Staff;
using Clinic.Sdk.Shared.Attributes;

namespace Clinic.Application.Services;

[ScopedService]
public class StaffService : IStaffService
{
    private readonly IStaffRepository _repo;

    public StaffService(IStaffRepository repo) => _repo = repo;

    public async Task<List<StaffResponse>> GetAllAsync(CancellationToken ct = default)
    {
        var spec = new StaffDefaultSpecification();
        var items = await _repo.ListAsync(spec, ct);
        return items.Select(x => new StaffResponse(x.Id.Value, x.FirstName, x.LastName, x.Title, x.MedicalSystemNumber, x.IsActive)).ToList();
    }

    public async Task<StaffResponse> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var spec = new StaffByIdSpecification(new StaffId(id));
        var item = await _repo.FirstOrDefaultAsync(spec, ct)
            ?? throw new Clinic.Sdk.Server.Shared.Exceptions.NotFoundException("Staff not found");
        return new StaffResponse(item.Id.Value, item.FirstName, item.LastName, item.Title, item.MedicalSystemNumber, item.IsActive);
    }

    public async Task<Guid> CreateAsync(CreateStaffRequest request, CancellationToken ct = default)
    {
        var entity = Staff.Create(request.FirstName, request.LastName, request.Title);
        entity.SetMedicalSystemNumber(request.MedicalSystemNumber);
        await _repo.AddAsync(entity, ct);
        return entity.Id.Value;
    }

    public async Task UpdateAsync(Guid id, UpdateStaffRequest request, CancellationToken ct = default)
    {
        var spec = new StaffByIdSpecification(new StaffId(id));
        var entity = await _repo.FirstOrDefaultAsync(spec, ct)
            ?? throw new Clinic.Sdk.Server.Shared.Exceptions.NotFoundException("Staff not found");
        entity.Update(request.FirstName, request.LastName, request.Title);
        entity.SetMedicalSystemNumber(request.MedicalSystemNumber);
        await _repo.UpdateAsync(entity, ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var spec = new StaffByIdSpecification(new StaffId(id));
        var entity = await _repo.FirstOrDefaultAsync(spec, ct)
            ?? throw new Clinic.Sdk.Server.Shared.Exceptions.NotFoundException("Staff not found");
        await _repo.DeleteAsync(entity, ct);
    }
}
