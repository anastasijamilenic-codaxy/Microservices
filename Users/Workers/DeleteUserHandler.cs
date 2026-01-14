using ConductorSharp.Engine;
using ConductorSharp.Engine.Builders.Metadata;
using MediatR;
using System.ComponentModel.DataAnnotations;
using Users.Models;
using Users.Repositories;

namespace Users.Workers
{
    public class DeleteUserRequest : IRequest<DeleteUserResponse>
    {
        [Required]

        public string Username { get; set; }
    }

    public class DeleteUserResponse
    { 
        public bool isDeleted { get; set; }
    }

    [OriginalName("USERS_delete")]

    public class DeleteUserHandler : TaskRequestHandler<DeleteUserRequest, DeleteUserResponse>
    {
        private readonly IUserRepository _repository;

        public DeleteUserHandler(IUserRepository repository)
        {
            _repository = repository;
        }
        public override Task<DeleteUserResponse> Handle(DeleteUserRequest request, CancellationToken cancellationToken)
        {
            _repository.Delete(request.Username);

            return Task.FromResult(new DeleteUserResponse { isDeleted = true });
        }
    }
}
