using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Cyrp.Core.interfaces;
using Cyrp.Core.Limits;
using Cyrp.Core.Schemas;
using Microsoft.Extensions.AI;

namespace Cyrp.Infrastructure.openai
{
    public class ChatAnalysisService : IChatAnalysisService
    {
        private readonly IChatClient _chatClient;
        private readonly OpenAILimits _limits;
        public ChatAnalysisService(IChatClient chatClient, OpenAILimits limits)
        {
            _chatClient = chatClient;
            _limits = limits;
        }

        public Task<AudioAnalysis> AnalisarAsync(string transcricao, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }
    }
}