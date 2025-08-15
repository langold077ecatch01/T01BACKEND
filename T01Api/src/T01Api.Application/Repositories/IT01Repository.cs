// src/T01Api.Application/Repositories/IT01Repository.cs
using T01Api.Domain.Entities;

namespace T01Api.Application.Repositories;

public interface IT01Repository
{
    Task AddAsync(T01 entity);
}
