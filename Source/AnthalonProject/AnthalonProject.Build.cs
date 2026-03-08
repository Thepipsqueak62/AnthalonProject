// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class AnthalonProject : ModuleRules
{
	public AnthalonProject(ReadOnlyTargetRules Target) : base(Target)
	{
		PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

		PublicDependencyModuleNames.AddRange(new string[] {
			"Core",
			"CoreUObject",
			"Engine",
			"InputCore",
			"EnhancedInput",
			"AIModule",
			"StateTreeModule",
			"GameplayStateTreeModule",
			"UMG",
			"Slate"
		});

		PrivateDependencyModuleNames.AddRange(new string[] { });

		PublicIncludePaths.AddRange(new string[] {
			"AnthalonProject",
			"AnthalonProject/Variant_Platforming",
			"AnthalonProject/Variant_Platforming/Animation",
			"AnthalonProject/Variant_Combat",
			"AnthalonProject/Variant_Combat/AI",
			"AnthalonProject/Variant_Combat/Animation",
			"AnthalonProject/Variant_Combat/Gameplay",
			"AnthalonProject/Variant_Combat/Interfaces",
			"AnthalonProject/Variant_Combat/UI",
			"AnthalonProject/Variant_SideScrolling",
			"AnthalonProject/Variant_SideScrolling/AI",
			"AnthalonProject/Variant_SideScrolling/Gameplay",
			"AnthalonProject/Variant_SideScrolling/Interfaces",
			"AnthalonProject/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
