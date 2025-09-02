from sentence_transformers import SentenceTransformer
import asyncio
import grpc
from grpc import aio
""" Her henter vi inn de ferdiggenererte filene som vi genererte via grpc tooling """
from generated import embedding_pb2 as api
from generated import embedding_pb2_grpc as grpc_server

class EmbeddingService(grpc_server.EmbeddingServiceServicer):
    def __init__(self) -> None:
        self._model = SentenceTransformer('sentence-transformers/all-MiniLM-L6-v2')
    def Embed(self, request, context):
        """ Vi ser at grpc namespacet har statuskoder satt opp for spesifikke hendelser, som f.eks abort. Vi kan også bruke de via grpc namespacet. """
        if request.texts is None:
            context.set_code(grpc.StatusCode.ABORTED)
            context.set_details("Missing texts to embedd")
            context.abort()
        texts = list(request.texts)
        result = self._model.encode_query(texts)
        print(result)
        return api.EmbedResponse( # type:ignore
            """ numpy arrays har en enkel måte å konvertere direkte til bytes. """
            data = result.tobytes(), # type: ignore
            shape = result.shape, # type: ignore
            dtype = str(result.dtype),  # type: ignore
            """ fortran_order har med forventet struktur på bytes å gjøre, i noen situasjoner er første halvdel av bits i byten det som heter significant, i.e. datastrukturen starter enten i føste eller andre halvdel av bytes. """
            fortran_order = result.flags["F_CONTIGUOUS"] # type: ignore
        )
    
async def serve_async(port: int = 50051):
    server = aio.server()
    grpc_server.add_EmbeddingServiceServicer_to_server(EmbeddingService(), server=server)
    server.add_insecure_port(f"[::]:{port}")
    await server.start()
    print("Server has started ...")
    await server.wait_for_termination()

if __name__ == "__main__":
    print("Starting server")
    asyncio.run(serve_async())