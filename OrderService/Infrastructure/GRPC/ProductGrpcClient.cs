using Grpc.Net.Client;
using Proto;

namespace OrderAPI.GRPC
{
    public class ProductGrpcClient
    {
        private readonly ProductGrpcService.ProductGrpcServiceClient _client;

        public ProductGrpcClient(string url)
        {
            var channel = GrpcChannel.ForAddress(url);
            _client = new ProductGrpcService.ProductGrpcServiceClient(channel);
        }

        public async Task<GetProductResponse> GetProductByIdAsync(int id)
        {
            return await _client.GetProductByIdAsync(new GetProductRequest { ProductId = id });
        }
    }

}
