using ConductorSharp.Engine;
using ConductorSharp.Engine.Builders.Metadata;
using MediatR;
using System.ComponentModel.DataAnnotations;
using Users.Models;
using Users.Repositories;

namespace Users.Workers
{
    public class GetUserRequest : IRequest<GetUserResponse>
    {
        [Required]
        public string Username { get; set; }
    }

    public class GetUserResponse
    {
        public User User { get; set; }
    }

    [OriginalName("USERS_get")]

    public class GetUserHandler : TaskRequestHandler<GetUserRequest, GetUserResponse>
    {
        private readonly IUserRepository _repository;

        public GetUserHandler(IUserRepository repository)
        {
            _repository = repository;
        }
        public override Task<GetUserResponse> Handle(GetUserRequest request, CancellationToken cancellationToken)
        {
            return Task.FromResult(new GetUserResponse
            {
                User = _repository.Get(request.Username)
            });
        }
    }
}
