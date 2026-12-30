using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Threading.Tasks;
using Microsoft.Extensions.AI;
using Xunit;

namespace cyrp.tests
{
    public class ClientTesting
    {
        [Fact]
        public async Task Validate_FalseClientOutput()
        {
            string txt = "Olá, mundo!";

            var cliente = new ClienteFalso(txt);
            var res = await cliente.GetResponseAsync(
                [ 
                    new ChatMessage(ChatRole.System, "Me retorne o texto enviado.") ,
                    new ChatMessage(ChatRole.User, txt) 
                ]
            );            
                
            Assert.NotNull(txt);
            Assert.NotEmpty(txt);
            Assert.Equal(res.Text, txt);
        }

        [Theory]
        [InlineData(10)]
        [InlineData(15)]
        [InlineData(40)]
        public async Task Validate_ChatClient_OnMaxTranscriptTokens(int maxTranscriptsTokens)
        {
            
        }

        [Fact]
        public async Task Validate_ChatFinishReason_Length()
        {
            
        }
    }
}