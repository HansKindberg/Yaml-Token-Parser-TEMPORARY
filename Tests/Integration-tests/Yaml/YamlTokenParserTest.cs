using HansKindberg.Text.Formatting.Yaml;
using Shared.Extensions;
using YamlDotNet.Core;
using YamlDotNet.Core.Tokens;

namespace IntegrationTests.Yaml
{
	public class YamlTokenParserTest
	{
		#region Fields

		private static readonly DirectoryInfo _resourcesDirectory = new(Path.Combine(Global.ProjectDirectory.FullName, "Yaml", "Resources", "General"));

		#endregion

		#region Methods

		private static async Task<YamlTokenParser> CreateYamlTokenParser()
		{
			await Task.CompletedTask;

			return new YamlTokenParser();
		}

		private static async Task<string> GetFileText(string path)
		{
			await Task.CompletedTask;

			// ReSharper disable MethodHasAsyncOverload
			return File.ReadAllText(path).ResolveNewLine();
			// ReSharper restore MethodHasAsyncOverload
		}

		private static async Task<string> GetYaml(string fileName)
		{
			return await GetFileText(Path.Combine(_resourcesDirectory.FullName, $"{fileName}.yml"));
		}

		[Theory]
		[InlineData("BlockSequence-01", 10, 1, 0, 1, 3, 0, 0)]
		[InlineData("BlockSequence-02", 13, 0, 1, 1, 3, 0, 0)]
		[InlineData("BlockSequence-03", 10, 1, 0, 1, 3, 0, 0)]
		[InlineData("BlockSequence-04", 15, 1, 1, 2, 3, 0, 0)]
		[InlineData("BlockSequence-05", 24, 1, 2, 3, 3, 0, 0)]
		[InlineData("BlockSequence-06", 29, 1, 3, 4, 3, 0, 0)]
		[InlineData("BlockSequence-07", 24, 1, 2, 3, 3, 0, 0)]
		[InlineData("BlockSequence-08", 27, 0, 3, 3, 3, 0, 0)]
		[InlineData("BlockSequence-09", 10, 1, 0, 1, 3, 0, 0)]
		[InlineData("BlockSequence-10", 13, 0, 1, 1, 3, 0, 0)]
		[InlineData("BlockSequence-11", 10, 1, 0, 1, 3, 0, 0)]
		[InlineData("BlockSequence-12", 15, 1, 1, 2, 3, 0, 0)]
		[InlineData("BlockSequence-13", 24, 1, 2, 3, 3, 0, 0)]
		[InlineData("BlockSequence-14", 29, 1, 3, 4, 3, 0, 0)]
		[InlineData("BlockSequence-15", 24, 1, 2, 3, 3, 0, 0)]
		[InlineData("BlockSequence-16", 27, 0, 3, 3, 3, 0, 0)]
		[InlineData("BlockSequence-17", 12, 1, 0, 1, 3, 2, 2)]
		[InlineData("BlockSequence-18", 15, 0, 1, 1, 3, 2, 2)]
		[InlineData("BlockSequence-19", 12, 1, 0, 1, 3, 2, 2)]
		[InlineData("BlockSequence-20", 17, 1, 1, 2, 3, 2, 2)]
		[InlineData("BlockSequence-21", 26, 1, 2, 3, 3, 2, 2)]
		[InlineData("BlockSequence-22", 31, 1, 3, 4, 3, 2, 2)]
		[InlineData("BlockSequence-23", 26, 1, 2, 3, 3, 2, 2)]
		[InlineData("BlockSequence-24", 29, 0, 3, 3, 3, 2, 2)]
		[InlineData("BlockSequence-25", 163, 2, 13, 15, 18, 17, 12)]
		public async Task Parse_BlockSequence_ShouldWorkProperly(string fileName, int expectedNumberOfTokens, int expectedNumberOfBlockSequenceStart, int expectedNumberOfBlockMappingStart, int expectedNumberOfBlockEnd, int expectedNumberOfBlockEntry, int expectedNumberOfComments, int expectedNumberOfInlineComments)
		{
			var value = await GetYaml(fileName);

			var parser = await CreateYamlTokenParser();
			var tokens = await parser.Parse(value);

			Assert.Equal(expectedNumberOfTokens, tokens.Count);
			Assert.Equal(expectedNumberOfBlockSequenceStart, tokens.Count(token => token is BlockSequenceStart));
			Assert.Equal(expectedNumberOfBlockMappingStart, tokens.Count(token => token is BlockMappingStart));
			Assert.Equal(expectedNumberOfBlockEnd, tokens.Count(token => token is BlockEnd));
			Assert.Equal(expectedNumberOfBlockEntry, tokens.Count(token => token is BlockEntry));
			Assert.Equal(expectedNumberOfComments, tokens.Count(token => token is Comment));
			Assert.Equal(expectedNumberOfInlineComments, tokens.Count(token => token is Comment { IsInline: true }));
		}

		[Theory]
		[InlineData("Document-Start-01 - Copy 03", 108, 0, 5, 5, 2, 2, 0)]
		//[InlineData("Document-Start-01 - Copy 04", 107, 0, 5, 5, 2, 2, 0)]
		public async Task Parse_DocumentStart_ShouldWorkProperly(string fileName, int expectedNumberOfTokens, int expectedNumberOfBlockSequenceStart, int expectedNumberOfBlockMappingStart, int expectedNumberOfBlockEnd, int expectedNumberOfBlockEntry, int expectedNumberOfComments, int expectedNumberOfInlineComments)
		{
			var value = await GetYaml(fileName);

			var parser = await CreateYamlTokenParser();
			var tokens = await parser.Parse(value);

			Assert.Equal(expectedNumberOfTokens, tokens.Count);
			Assert.Equal(expectedNumberOfBlockSequenceStart, tokens.Count(token => token is BlockSequenceStart));
			Assert.Equal(expectedNumberOfBlockMappingStart, tokens.Count(token => token is BlockMappingStart));
			Assert.Equal(expectedNumberOfBlockEnd, tokens.Count(token => token is BlockEnd));
			Assert.Equal(expectedNumberOfBlockEntry, tokens.Count(token => token is BlockEntry));
			Assert.Equal(expectedNumberOfComments, tokens.Count(token => token is Comment));
			Assert.Equal(expectedNumberOfInlineComments, tokens.Count(token => token is Comment { IsInline: true }));
		}

		[Theory]
		[InlineData("Invalid-01")]
		public async Task Parse_IfYamlIsInvalid_ShouldThrowASemanticErrorException(string fileName)
		{
			var value = await GetYaml(fileName);

			var parser = await CreateYamlTokenParser();

			var semanticErrorException = await Assert.ThrowsAsync<SemanticErrorException>(async () => await parser.Parse(value));

			Assert.NotNull(semanticErrorException);
		}

		[Theory]
		[InlineData("Comments-01", 3)]
		[InlineData("Comments-02", 16)]
		[InlineData("Comments-03", 4)]
		[InlineData("Comments-04", 6)]
		[InlineData("Comments-05", 8)]
		[InlineData("Comments-06", 19)]
		[InlineData("Comments-07", 18)]
		[InlineData("Comments-08", 5)]
		[InlineData("Comments-09", 6)]
		[InlineData("Comments-10", 23)]
		[InlineData("Documents-01", 5)]
		[InlineData("Documents-02", 9)]
		[InlineData("Documents-03", 25)]
		[InlineData("Documents-04", 39)]
		[InlineData("Documents-Directives-Comments-01", 5)]
		[InlineData("Documents-Directives-Comments-02", 6)]
		[InlineData("Documents-Directives-Comments-03", 8)]
		[InlineData("Documents-Directives-Comments-04", 9)]
		[InlineData("Documents-Directives-Comments-05", 22)]
		[InlineData("Documents-Directives-Comments-06", 31)]
		[InlineData("Empty-01", 2)]
		[InlineData("Empty-02", 2)]
		[InlineData("Nodes-With-Comments-01", 16)]
		[InlineData("Nodes-With-Comments-02", 52)]
		[InlineData("Yaml-01", 9)]
		[InlineData("Yaml-02", 14)]
		[InlineData("Yaml-03", 33)]
		[InlineData("Yaml-04", 15)]
		[InlineData("Yaml-05", 10)]
		[InlineData("Yaml-06", 13)]
		[InlineData("Yaml-07", 14)]
		[InlineData("Yaml-08", 11)]
		[InlineData("Yaml-09", 12)]
		[InlineData("Yaml-10", 17)]
		[InlineData("Yaml-11", 18)]
		[InlineData("Yaml-12", 18)]
		[InlineData("Yaml-14", 16)]
		[InlineData("Yaml-15", 128)]
		[InlineData("Yaml-16", 28)]
		[InlineData("Yaml-17", 12)]
		[InlineData("Yaml-18", 29)]
		[InlineData("Yaml-19", 15)]
		[InlineData("Yaml-50", 348)]
		public async Task Parse_ShouldWorkProperly(string fileName, int expectedNumberOfTokens)
		{
			var value = await GetYaml(fileName);

			var parser = await CreateYamlTokenParser();
			var tokens = await parser.Parse(value);

			Assert.Equal(expectedNumberOfTokens, tokens.Count);
		}

		#endregion
	}
}