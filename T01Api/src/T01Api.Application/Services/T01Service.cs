// src/T01Api.Application/Services/T01Service.cs
using T01Api.Application.Repositories;
using T01Api.Domain.Entities;

namespace T01Api.Application.Services;

public class T01Service
{
    private readonly IT01Repository _repository;

    public T01Service(IT01Repository repository)
    {
        _repository = repository;
    }

    public async Task<T01> CreateAsync(string name)
    {
        var entity = new T01 { Name = name };
        entity.Validate(); // 業務邏輯檢查
        await _repository.AddAsync(entity);
        return entity;
    }
}
