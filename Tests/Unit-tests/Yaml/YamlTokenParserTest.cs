using HansKindberg.Text.Formatting.Yaml;
using YamlDotNet.Core;
using YamlDotNet.Core.Tokens;

namespace UnitTests.Yaml
{
	public class YamlTokenParserTest
	{
		#region Methods

		[Theory]
		[InlineData("[1]", 1)]
		[InlineData("[1,2]", 2)]
		[InlineData("[a,b,c,d]", 4)]
		[InlineData("[a, b, c, d]", 4)]
		[InlineData("[{a: b},{c: d},{e: f}]", 3)]
		public async Task AddMissingFlowEntries_ShouldWorkProperly(string value, int expectedNumberOfFlowEntries)
		{
			var tokens = Parse(value);
			Assert.Equal(expectedNumberOfFlowEntries - 1, tokens.Count(token => token is FlowEntry));

			await new YamlTokenParser().AddMissingFlowEntries(tokens);
			Assert.Equal(expectedNumberOfFlowEntries, tokens.Count(token => token is FlowEntry));
		}

		[Theory]
		[InlineData("[1]", 0, 1)]
		[InlineData("[1,2]", 1, 2)]
		[InlineData("[a,b,c,d]", 3, 4)]
		[InlineData("[a, b, c, d]", 3, 4)]
		[InlineData("[{a: b},{c: d},{e: f}]", 2, 3)]
		[InlineData("{{a: b},{c: d},{e: f}}", 2, 0)]
		[InlineData("a: {{b: c},{d: e},{f: g}}", 2, 0)]
		public async Task CorrectTokens_ShouldWorkProperly(string value, int expectedNumberOfFlowEntriesBefore, int expectedNumberOfFlowEntries)
		{
			var tokens = Parse(value);
			Assert.Equal(expectedNumberOfFlowEntriesBefore, tokens.Count(token => token is FlowEntry));

			await new YamlTokenParser().CorrectTokens(tokens);
			Assert.Equal(expectedNumberOfFlowEntries, tokens.Count(token => token is FlowEntry));
		}

		private static List<Token> Parse(string value)
		{
			var tokens = new List<Token>();

			using(var stringReader = new StringReader(value))
			{
				var scanner = new Scanner(stringReader, false);

				while(scanner.MoveNext())
				{
					tokens.Add(scanner.Current!);
				}
			}

			return tokens;
		}

		[Theory]
		[InlineData("{{a: b},{c: d},{e: f}}", 2, 0)]
		[InlineData("a: {{b: c},{d: e},{f: g}}", 2, 0)]
		public async Task RemoveInvalidFlowEntries_ShouldWorkProperly(string value, int expectedNumberOfFlowEntriesBefore, int expectedNumberOfFlowEntries)
		{
			var tokens = Parse(value);
			Assert.Equal(expectedNumberOfFlowEntriesBefore, tokens.Count(token => token is FlowEntry));

			await new YamlTokenParser().RemoveInvalidFlowEntries(tokens);

			Assert.Equal(expectedNumberOfFlowEntries, tokens.Count(token => token is FlowEntry));
		}

		#endregion
	}
}