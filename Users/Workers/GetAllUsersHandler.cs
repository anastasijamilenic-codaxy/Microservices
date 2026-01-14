using ConductorSharp.Engine;
using ConductorSharp.Engine.Builders.Metadata;
using MediatR;
using Users.Models;
using Users.Repositories;

namespace Users.Workers
{
    public class GetAllUsersRequest : IRequest<GetAllUsersResponse> { }

    public class GetAllUsersResponse
    {
        public List<User> Users { get; set; } = new();
    }

    [OriginalName("USERS_get_all")]
    public class GetAllUsersHandler : TaskRequestHandler<GetAllUsersRequest, GetAllUsersResponse>
    {
        private readonly IUserRepository _repository;

        public GetAllUsersHandler(IUserRepository repository)
        {
            _repository = repository;
        }
        public override Task<GetAllUsersResponse> Handle(GetAllUsersRequest request, CancellationToken cancellationToken)
        {
            return Task.FromResult(
                new GetAllUsersResponse
                {
                    Users = _repository.GetAll().ToList()
                });
        }
    }
}
