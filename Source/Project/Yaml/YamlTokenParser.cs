using HansKindberg.Text.Formatting.Collections.Generic.Extensions;
using YamlDotNet.Core;
using YamlDotNet.Core.Tokens;

namespace HansKindberg.Text.Formatting.Yaml
{
	public class YamlTokenParser
	{
		#region Methods

		protected internal virtual async Task AddMissingFlowEntries(IList<Token> tokens)
		{
			if(tokens == null)
				throw new ArgumentNullException(nameof(tokens));

			await Task.CompletedTask;

			for(var i = tokens.Count - 1; i >= 0; i--)
			{
				var token = tokens[i];

				if(token is not FlowSequenceStart)
					continue;

				var nextIndex = i + 1;

				if(nextIndex >= tokens.Count)
					continue;

				tokens.Insert(nextIndex, new FlowEntry(token.Start, token.End));
			}
		}

		protected internal virtual async Task CorrectTokens(IList<Token> tokens)
		{
			await this.AddMissingFlowEntries(tokens);
			await this.RemoveInvalidFlowEntries(tokens);
		}

		protected internal virtual async Task<IScanner> CreateScanner(TextReader textReader)
		{
			await Task.CompletedTask;

			return new Scanner(textReader, false);
		}

		public virtual async Task<IList<Token>> Parse(string value)
		{
			if(value == null)
				throw new ArgumentNullException(nameof(value));

			var tokens = new List<Token>();

			using(var stringReader = new StringReader(value))
			{
				var scanner = await this.CreateScanner(stringReader);

				while(scanner.MoveNext())
				{
					tokens.Add(scanner.Current!);
				}
			}

			await this.CorrectTokens(tokens);

			await this.SortTokens(tokens);

			await this.ResolveInlineComments(tokens);

			return tokens;
		}

		protected internal virtual async Task RemoveInvalidFlowEntries(IList<Token> tokens)
		{
			if(tokens == null)
				throw new ArgumentNullException(nameof(tokens));

			await Task.CompletedTask;

			var flowStack = new Stack<Token>();

			for(var i = 0; i < tokens.Count; i++)
			{
				var token = tokens[i];

				if(token is FlowMappingStart or FlowSequenceStart)
				{
					flowStack.Push(token);
					continue;
				}

				if(token is FlowMappingEnd && flowStack.Peek() is FlowMappingStart)
				{
					flowStack.Pop();
					continue;
				}

				if(token is FlowSequenceEnd && flowStack.Peek() is FlowSequenceStart)
				{
					flowStack.Pop();
					continue;
				}

				if(token is not FlowEntry)
					continue;

				if(flowStack.Peek() is FlowSequenceStart)
					continue;

				tokens.RemoveAt(i);
				i--;
			}
		}

		/// <summary>
		/// Make inline comments, that are not, to inline comments.
		/// </summary>
		protected internal virtual async Task ResolveInlineComments(IList<Token> tokens)
		{
			if(tokens == null)
				throw new ArgumentNullException(nameof(tokens));

			await Task.CompletedTask;

			var standaloneComments = tokens.OfType<Comment>().Where(comment => !comment.IsInline).ToList();

			var inlineCommentsToResolve = new Dictionary<Comment, Comment>();

			foreach(var standaloneComment in standaloneComments)
			{
				if(!tokens.Any(token => token is not Comment && token.Start.Line == standaloneComment.Start.Line && token.Start.Column < standaloneComment.Start.Column))
					continue;

				inlineCommentsToResolve.Add(standaloneComment, new Comment(standaloneComment.Value, true, standaloneComment.Start, standaloneComment.End));
			}

			foreach(var entry in inlineCommentsToResolve)
			{
				var index = tokens.IndexOf(entry.Key);
				tokens[index] = entry.Value;
			}
		}

		protected internal virtual async Task SortTokens(IList<Token> tokens)
		{
			if(tokens == null)
				throw new ArgumentNullException(nameof(tokens));

			await Task.CompletedTask;

			// We need a stable sort. That is, the original order of the tokens must not change if they are considered equal.
			// Linq's OrderBy has a stable sort, List<T>.Sort() has not.
			var sortedTokens = tokens.OrderBy(token => token.Start.Line).ThenBy(token => token.Start.Column).ToList();
			tokens.Clear();
			tokens.AddRange(sortedTokens);
		}

		#endregion
	}
}