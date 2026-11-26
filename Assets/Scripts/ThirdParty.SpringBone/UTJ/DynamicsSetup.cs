using System;
using System.Collections.Generic;
using System.Linq;
using UTJ.StringQueueExtensions;
using UnityEngine;

namespace UTJ
{
	public class DynamicsSetup
	{
		public class ImportSettings
		{
			public bool ImportSpringBones { get; set; }

			public bool ImportCollision { get; set; }

			public ImportSettings()
			{
				ImportSpringBones = true;
				ImportCollision = true;
			}

			public ImportSettings(ImportSettings sourceSettings)
			{
				ImportSpringBones = sourceSettings.ImportSpringBones;
				ImportCollision = sourceSettings.ImportCollision;
			}
		}

		public class ParseMessage
		{
			public string Message { get; private set; }

			public string SourceLine { get; private set; }

			public string Exception { get; private set; }

			public UnityEngine.Object Context { get; private set; }

			public ParseMessage(string message, string sourceLine = "", string exception = "", UnityEngine.Object context = null)
			{
				Message = message;
				SourceLine = sourceLine;
				Exception = exception;
				Context = context;
			}

			public ParseMessage(string message, global::System.Collections.Generic.IEnumerable<string> sourceLineItems, string exception = "", UnityEngine.Object context = null)
			{
				Message = message;
				SourceLine = ((sourceLineItems == null) ? "" : (string.Join(", ", sourceLineItems.ToArray()) + "\n"));
				Exception = exception;
				Context = context;
			}

			public string ToLogMessage()
			{
				string text = Message;
				if (!string.IsNullOrEmpty(SourceLine))
				{
					text = text + "\n" + SourceLine;
				}
				if (string.IsNullOrEmpty(Exception))
				{
					return text;
				}
				return text + "\n\n" + Exception;
			}
		}

		public class ParseResults
		{
			public DynamicsSetup Setup { get; private set; }

			public global::System.Collections.Generic.List<global::UTJ.DynamicsSetup.ParseMessage> Errors { get; private set; }

			public bool HasErrors => Errors.Count > 0;

			public ParseResults()
			{
				Setup = null;
				Errors = new global::System.Collections.Generic.List<global::UTJ.DynamicsSetup.ParseMessage>(0);
			}

			public ParseResults(DynamicsSetup setup, global::System.Collections.Generic.IEnumerable<global::UTJ.DynamicsSetup.ParseMessage> errors)
			{
				Setup = setup;
				Errors = errors.ToList();
			}

			public static ParseResults Failure(string error)
			{
				global::System.Collections.Generic.List<global::UTJ.DynamicsSetup.ParseMessage> list = new global::System.Collections.Generic.List<global::UTJ.DynamicsSetup.ParseMessage>();
				list.Add(new ParseMessage(error));
				return new ParseResults(null, list);
			}

			public static ParseResults Failure(global::System.Collections.Generic.IEnumerable<global::UTJ.DynamicsSetup.ParseMessage> errors)
			{
				return new ParseResults(null, errors);
			}

			public void LogErrors()
			{
				foreach (ParseMessage item in Errors)
				{
					global::UnityEngine.Debug.LogError(item.ToLogMessage(), item.Context);
				}
			}
		}

		private const int UnknownVersion = -1;

		private ImportSettings importSettings;

		private global::UnityEngine.GameObject springBoneRoot;

		private global::UnityEngine.GameObject colliderRoot;

		private SpringBoneSerialization.ParsedSpringBoneSetup springBoneSetup;

		private SpringColliderSerialization.ParsedColliderSetup colliderSetup;

		public static bool BuildFromRecordText(global::UnityEngine.GameObject springBoneRoot, global::UnityEngine.GameObject colliderRoot, string recordText, ImportSettings importSettings = null, global::System.Collections.Generic.IEnumerable<string> requiredBones = null)
		{
			DynamicsSetup setup = ParseFromRecordText(springBoneRoot, colliderRoot, recordText, importSettings).Setup;
			setup?.Build(requiredBones);
			return setup != null;
		}

		public static ParseResults ParseFromRecordText(global::UnityEngine.GameObject springBoneRoot, global::UnityEngine.GameObject colliderRoot, string recordText, ImportSettings importSettings = null)
		{
			string paramName;
			if (!(springBoneRoot == null))
			{
				if (!(colliderRoot == null))
				{
					if (recordText != null)
					{
						ParseResults parseResults = InternalParseFromRecordText(springBoneRoot, colliderRoot, recordText, importSettings);
						parseResults.LogErrors();
						return parseResults;
					}
					paramName = "recordText";
				}
				else
				{
					paramName = "colliderRoot";
				}
			}
			else
			{
				paramName = "springBoneRoot";
			}
			throw new global::System.ArgumentNullException(paramName);
		}

		public void Build(global::System.Collections.Generic.IEnumerable<string> requiredBones = null)
		{
			ImportSettings importSettings = this.importSettings;
			if (importSettings.ImportCollision)
			{
				SpringColliderSerialization.ParsedColliderSetup parsedColliderSetup = colliderSetup;
				if (parsedColliderSetup != null)
				{
					parsedColliderSetup.BuildObjects(colliderRoot);
					importSettings = this.importSettings;
				}
			}
			if (importSettings.ImportSpringBones)
			{
				springBoneSetup?.BuildObjects(springBoneRoot, colliderRoot, requiredBones);
			}
		}

		public static int GetVersionFromSetupRecords(global::System.Collections.Generic.List<global::UTJ.TextRecordParsing.Record> sourceRecords, out TextRecordParsing.Record versionRecord)
		{
			versionRecord = sourceRecords.FirstOrDefault((TextRecordParsing.Record item) => item.GetString(0).ToLowerInvariant() == "version");
			TextRecordParsing.Record record = versionRecord;
			int output;
			if (record != null)
			{
				output = -1;
				bool flag = record.TryGetInt(1, ref output);
			}
			else
			{
				output = -1;
			}
			return output;
		}

		public static object SerializeObjectFromStrings(global::System.Type type, global::System.Collections.Generic.IEnumerable<string> sourceItems, string firstOptionalField, ref ParseMessage error)
		{
			try
			{
				return new global::System.Collections.Generic.Queue<string>(sourceItems).DequeueObject(type, firstOptionalField);
			}
			catch (global::System.Exception ex)
			{
				error = new ParseMessage("Error building " + type.ToString(), sourceItems, ex.ToString());
				return null;
			}
		}

		public static T SerializeObjectFromStrings<T>(global::System.Collections.Generic.IEnumerable<string> sourceItems, string firstOptionalField, ref ParseMessage error) where T : class
		{
			T val2;
			if (SerializeObjectFromStrings(typeof(T), sourceItems, firstOptionalField, ref error) is T val)
			{
				val2 = val;
				if (val2 == null)
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				val2 = null;
			}
			return val2;
		}

		private static int GetVersionFromSetupRecords(global::System.Collections.Generic.List<global::UTJ.TextRecordParsing.Record> sourceRecords)
		{
			TextRecordParsing.Record versionRecord;
			return GetVersionFromSetupRecords(sourceRecords, out versionRecord);
		}

		private static bool VerifyVersionAndDetectContents(string recordText, ImportSettings importSettings, out string errorMessage)
		{
			errorMessage = "";
			int versionFromSetupRecords;
			object arg;
			string format;
			try
			{
				versionFromSetupRecords = GetVersionFromSetupRecords(TextRecordParsing.ParseRecordsFromText(recordText), out var _);
			}
			catch (global::System.Exception ex)
			{
				string text = ex.ToString();
				arg = text;
				format = "SpringBoneSetup: \ufffd\ufffd\ufffd\u0303e\ufffdL\ufffdX\ufffdg\ufffdf\ufffd[\ufffd^\ufffd\ufffdǂݍ\ufffd\ufffd߂܂\ufffd\ufffd\ufffdł\ufffd\ufffd\ufffd\ufffdI\n\n{0}";
				errorMessage = string.Format(format, arg);
				return false;
			}
			if (versionFromSetupRecords != -1)
			{
				if ((uint)(versionFromSetupRecords + -3) < 2u)
				{
					if (versionFromSetupRecords <= 3)
					{
						importSettings.ImportCollision = false;
						return true;
					}
					return true;
				}
				arg = versionFromSetupRecords;
				format = "SpringBoneSetup: \ufffdf\ufffd[\ufffd^\ufffd\u0303o\ufffd[\ufffdW\ufffd\ufffd\ufffd\ufffd\ufffd\u0351Ή\ufffd\ufffd\ufffd\ufffdĂ\ufffd\ufffd܂\ufffd\ufffd\ufffdI\nVersion: {0}";
				errorMessage = string.Format(format, arg);
				return false;
			}
			if (recordText.ToLowerInvariant().Contains("[springbones]"))
			{
				return true;
			}
			importSettings.ImportSpringBones = false;
			return true;
		}

		private static ParseResults InternalParseFromRecordText(global::UnityEngine.GameObject springBoneRoot, global::UnityEngine.GameObject colliderRoot, string recordText, ImportSettings importSettings)
		{
			if (recordText.Length == 0)
			{
				return new ParseResults();
			}
			ImportSettings importSettings2 = ((importSettings == null) ? new ImportSettings() : new ImportSettings(importSettings));
			global::System.Collections.Generic.List<global::UTJ.DynamicsSetup.ParseMessage> list;
			SpringColliderSerialization.ParsedColliderSetup parsedColliderSetup;
			global::System.Collections.Generic.IEnumerable<string> inputValidColliderNames;
			SpringBoneSerialization.ParsedSpringBoneSetup parsedSpringBoneSetup;
			if (VerifyVersionAndDetectContents(recordText, importSettings2, out var errorMessage))
			{
				list = new global::System.Collections.Generic.List<global::UTJ.DynamicsSetup.ParseMessage>();
				if (importSettings2.ImportCollision)
				{
					parsedColliderSetup = SpringColliderSerialization.ParsedColliderSetup.ReadColliderSetupFromText(colliderRoot, recordText);
					if (parsedColliderSetup == null)
					{
						list.Add(new ParseMessage("\ufffd_\ufffdC\ufffdi\ufffd~\ufffdN\ufffdX\ufffdZ\ufffdb\ufffdg\ufffdA\ufffdb\ufffdv\ufffd\ufffd\ufffd\ufffd\ufffds\ufffd\ufffd\ufffd܂\ufffd\ufffd\ufffd\ufffdF\ufffd\ufffd\ufffdf\ufffd[\ufffd^\ufffdɃG\ufffd\ufffd\ufffd[\ufffd\ufffd\ufffd\ufffd\ufffd\ufffd܂\ufffd"));
						return ParseResults.Failure(list);
					}
					list.AddRange(parsedColliderSetup.Errors);
					if (importSettings2.ImportSpringBones)
					{
						inputValidColliderNames = parsedColliderSetup.GetColliderNames();
						goto IL_018b;
					}
					parsedSpringBoneSetup = null;
				}
				else
				{
					if (importSettings2.ImportSpringBones)
					{
						inputValidColliderNames = null;
						parsedColliderSetup = null;
						goto IL_018b;
					}
					parsedColliderSetup = null;
					parsedSpringBoneSetup = null;
				}
			}
			else
			{
				return ParseResults.Failure(errorMessage);
			}
			IL_0270:
			DynamicsSetup dynamicsSetup = new DynamicsSetup();
			dynamicsSetup.importSettings = importSettings2;
			dynamicsSetup.springBoneRoot = springBoneRoot;
			dynamicsSetup.colliderRoot = colliderRoot;
			dynamicsSetup.springBoneSetup = parsedSpringBoneSetup;
			dynamicsSetup.colliderSetup = parsedColliderSetup;
			return new ParseResults(dynamicsSetup, list);
			IL_018b:
			parsedSpringBoneSetup = SpringBoneSerialization.ParsedSpringBoneSetup.ReadSpringBoneSetupFromText(springBoneRoot, colliderRoot, recordText, inputValidColliderNames);
			if (parsedSpringBoneSetup == null)
			{
				list.Add(new ParseMessage("\ufffd_\ufffdC\ufffdi\ufffd~\ufffdN\ufffdX\ufffdZ\ufffdb\ufffdg\ufffdA\ufffdb\ufffdv\ufffd\ufffd\ufffd\ufffd\ufffds\ufffd\ufffd\ufffd܂\ufffd\ufffd\ufffd\ufffdF\ufffd\ufffd\ufffdf\ufffd[\ufffd^\ufffdɃG\ufffd\ufffd\ufffd[\ufffd\ufffd\ufffd\ufffd\ufffd\ufffd܂\ufffd"));
				return ParseResults.Failure(list);
			}
			list.AddRange(parsedSpringBoneSetup.Errors);
			goto IL_0270;
		}
	}
}
