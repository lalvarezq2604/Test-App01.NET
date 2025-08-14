using App01.Infrastructure.Repositories.Interface;

namespace App01.Infrastructure.Repositories;

public interface IUnitOfWork
{
    IUserRepository User { get; }
    IRoleRepository Role { get; }
}

public class UnitOfWork(
        IUserRepository userRepository,
        IRoleRepository roleRepository
    ) : IUnitOfWork
{
    public IUserRepository User { get; set; } = userRepository;
    public IRoleRepository Role { get; set; } = roleRepository;
}