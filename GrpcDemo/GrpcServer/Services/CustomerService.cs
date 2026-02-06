using Grpc.Core;
using GrpcServer.Protos;

namespace GrpcServer.Services
{
    public class CustomerService: Customer.CustomerBase
    {
        private readonly ILogger<CustomerService> _logger;
        public CustomerService (ILogger<CustomerService> logger)
        {
            _logger = logger;
        }

        public override Task<CustomerModel> GetCustomerInfo(CustomerLookUpModel request, ServerCallContext context)
        {
            CustomerModel output = new CustomerModel();
            
            if (request.UserId == 1)
            {
                output.FirstName = "Rohan";
                output.LastName = "Raikar";
            }
            else if (request.UserId == 2)
            {
                output.FirstName = "Jamie";
                output.LastName = "Smith";
            }
            else if (request.UserId == 3)
            {
                output.FirstName = "Jane";
                output.LastName = "Doe";
            }
            else
            {
                output.FirstName = "First Name";
                output.LastName = "Last Name";
            }

            return Task.FromResult(output);
        }

        public override async Task GetNewCustomer(NewCustomerRequest request, IServerStreamWriter<CustomerModel> responseStream, ServerCallContext context)
        {
            List<CustomerModel> customers = new List<CustomerModel>
            {
                new CustomerModel
                {
                    FirstName = "Rohan",
                    LastName = "Raikar",
                    EmailAddress = "rohanraikar7993@gmail.com",
                    Age = 24,
                    IsAlive = true
                },
                new CustomerModel
                {
                    FirstName = "Jim",
                    LastName = "Carry",
                    EmailAddress = "JimCarry@gmail.com",
                    Age = 64,
                    IsAlive = true
                },
                new CustomerModel
                {
                    FirstName = "Tom",
                    LastName = "Cruise",
                    EmailAddress = "TomCruise@gmail.com",
                    Age = 42,
                    IsAlive = true
                },
                new CustomerModel
                {
                    FirstName = "John",
                    LastName = "Wick",
                    EmailAddress = "JohnWick@gmail.com",
                    Age = 26,
                    IsAlive = true
                },
            };

            foreach (var cust in customers)
            {
                await Task.Delay(2000);
                await responseStream.WriteAsync(cust);
            }
        }
    }
}
