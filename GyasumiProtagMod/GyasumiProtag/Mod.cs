using Reloaded.Hooks.ReloadedII.Interfaces;
using Reloaded.Mod.Interfaces;
using GyasumiProtag.Template;
using GyasumiProtag.Configuration;
using CriFs.V2.Hook.Interfaces;
using SPD.File.Emulator.Interfaces;
using P5R.CostumeFramework.Interfaces;
using CriExtensions;

namespace GyasumiProtag
{

/// <summary>
/// Your mod logic goes here.
/// </summary>
public class Mod : ModBase // <= Do not Remove.
{
    /// <summary>
    /// Provides access to the mod loader API.
    /// </summary>
    private readonly IModLoader _modLoader;

    /// <summary>
    /// Provides access to the Reloaded.Hooks API.
    /// </summary>
    /// <remarks>This is null if you remove dependency on Reloaded.SharedLib.Hooks in your mod.</remarks>
    private readonly IReloadedHooks? _hooks;

    /// <summary>
    /// Provides access to the Reloaded logger.
    /// </summary>
    private readonly ILogger _logger;

    /// <summary>
    /// Entry point into the mod, instance that created this class.
    /// </summary>
    private readonly IMod _owner;

    /// <summary>
    /// Provides access to this mod's configuration.
    /// </summary>
    private Config _configuration;

    /// <summary>
    /// The configuration of the currently executing mod.
    /// </summary>
    private readonly IModConfig _modConfig;

    public Mod(ModContext context)
    {
        _modLoader = context.ModLoader;
        _hooks = context.Hooks;
        _logger = context.Logger;
        _owner = context.Owner;
        _configuration = context.Configuration;
        _modConfig = context.ModConfig;

            string modDir = _modLoader.GetDirectoryForModId(_modConfig.ModId);
            string modId = _modConfig.ModId;

            // Initialize file emulator controllers
            var criFsCtl = _modLoader.GetController<ICriFsRedirectorApi>();
            var costumeCtl = _modLoader.GetController<ICostumeApi>();
            var spdEmuCtl = _modLoader.GetController<ISpdEmulator>();

            if (criFsCtl == null || !criFsCtl.TryGetTarget(out var criFsApi)) { _logger.WriteLine("CRI FS missing → cpk and binds broken.", System.Drawing.Color.Red); return; }
            if (costumeCtl == null || !costumeCtl.TryGetTarget(out var costumeApi)) { _logger.WriteLine("Costume API missing → Costumes broken.", System.Drawing.Color.Red); return; }
            if (spdEmuCtl == null || !spdEmuCtl.TryGetTarget(out var spdEmu)) { _logger.WriteLine("SPD Emu missing → SPD merges broken.", System.Drawing.Color.Red); return; }

            // Exit model (black leotard)
            if (_configuration.PhantomSuitValue == Config.PhantomSuit.Default)
            {
            BindAllFilesIn(Path.Combine("OptionalModFiles", "ExitModel"), modDir, criFsApi, modId);
            }

            // Leotard Overhaul (Pure White or Red and Gold)
            if (_configuration.PhantomSuitValue == Config.PhantomSuit.PureWhite || _configuration.PhantomSuitValue == Config.PhantomSuit.RedGold)
            {
                string suitFolder = _configuration.PhantomSuitValue == Config.PhantomSuit.PureWhite ? "PureWhite" : "RedAndGold";
                costumeApi.AddCostumesFolder(modDir, Path.Combine(modDir, "OptionalModFiles", suitFolder, "CF"));
                BindAllFilesIn(Path.Combine("OptionalModFiles", suitFolder, "Bind"), modDir, criFsApi, modId);
            }

            // Gold Rapiers
            if (_configuration.GoldRapiers)
                BindAllFilesIn(Path.Combine("OptionalModFiles", "GoldenRapiers"), modDir, criFsApi, modId);

            // Winter Casual
            if (_configuration.WinterCasualValue != Config.WinterCasualRV.Default)
                {
                    string WinterCasualFolder = "";
                    if (_configuration.WinterCasualValue == Config.WinterCasualRV.BlueDressRV)
                        {
                            WinterCasualFolder = "BlueDress";
                        }
                    else if (_configuration.WinterCasualValue == Config.WinterCasualRV.YukikoWinterCasualRV)
                        {
                            WinterCasualFolder = "YukikoWinterCasual";
                        }
                    else if (_configuration.WinterCasualValue == Config.WinterCasualRV.YukikoWinterCasualRedRV)
                        {
                            WinterCasualFolder = "YukikoWinterCasualRedRibbon";
                        }
                    else if (_configuration.WinterCasualValue == Config.WinterCasualRV.YukariWinterCasualRV)
                        {
                            WinterCasualFolder = "YukariWinterCasual";
                        }
                    else if (_configuration.WinterCasualValue == Config.WinterCasualRV.YukariWinterCasualBlackTopRV)
                        {
                            WinterCasualFolder = "YukariWinterCasualBlackTop";
                        }
                    else if (_configuration.WinterCasualValue == Config.WinterCasualRV.ComfyHoodieRV)
                        {
                            WinterCasualFolder = "ComfyHoodie";
                        }
                    BindAllFilesIn(Path.Combine("OptionalModFiles", "WinterCasualOutfit", WinterCasualFolder), modDir, criFsApi, modId);
                }

            // Incognito
            if (_configuration.IncognitoValue != Config.IncognitoRV.Default)
                {
                    string IncognitoFolder = "";
                    if (_configuration.IncognitoValue == Config.IncognitoRV.WinterCasualIncognitoRV)
                        {
                            IncognitoFolder = "BaseWinterCasual";
                        }                    
                    else if (_configuration.IncognitoValue == Config.IncognitoRV.BlueDressIncognitoRV)
                        {
                            IncognitoFolder = "BlueDress";
                        }
                    else if (_configuration.IncognitoValue == Config.IncognitoRV.YukikoCasualIncognitoRV)
                        {
                            IncognitoFolder = "YukikoWinterCasual";
                        }
                    else if (_configuration.IncognitoValue == Config.IncognitoRV.YukariCasualIncognitoRV)
                        {
                            IncognitoFolder = "YukariWinterCasual";
                        }
                    else if (_configuration.IncognitoValue == Config.IncognitoRV.YukariCasualBlackTopIncognitoRV)
                        {
                            IncognitoFolder = "YukariWinterCasualBlackTop";
                        }                        
                    else if (_configuration.IncognitoValue == Config.IncognitoRV.ComfyHoodieIncognitoRV)
                        {
                            IncognitoFolder = "ComfyHoodie";
                        }
                    BindAllFilesIn(Path.Combine("OptionalModFiles", "IncognitoOutfit", IncognitoFolder), modDir, criFsApi, modId);
                }

            // Winter Uniform
            if (_configuration.WinterUniformValue != Config.WinterUniformRV.Default)
                {
                    string WinterUniformFolder = "";
                    if (_configuration.WinterUniformValue == Config.WinterUniformRV.WinterUnifTurtleSuspendRV)
                        {
                            WinterUniformFolder = "TurtleneckSuspenders";
                        }
                    else if (_configuration.WinterUniformValue == Config.WinterUniformRV.WinterUnifKotomoBeigeRV)
                        {
                            WinterUniformFolder = "BeigeKotomo";
                        }                        
                    BindAllFilesIn(Path.Combine("OptionalModFiles", "WinterUniform", WinterUniformFolder), modDir, criFsApi, modId);
                }

            // Midwinter Casual
            if (_configuration.MidWinterCasualValue != Config.MidWinterCasualRV.Default)
                {
                    string MidWinterCasualFolder = "";
                    if (_configuration.MidWinterCasualValue == Config.MidWinterCasualRV.RiseMidwinterCasualRV)
                        {
                            MidWinterCasualFolder = "RiseMidwinterCasual";
                        }
                    else if (_configuration.MidWinterCasualValue == Config.MidWinterCasualRV.FurCoatCasualRV)
                        {
                            MidWinterCasualFolder = "FurCoatCasual";
                        }
                    else if (_configuration.MidWinterCasualValue == Config.MidWinterCasualRV.MicaiahMWCasualRV)
                        {
                            MidWinterCasualFolder = "MicaiahMidwinterCasual";
                        }                        
                    BindAllFilesIn(Path.Combine("OptionalModFiles", "MidwinterCasualOutfit", MidWinterCasualFolder), modDir, criFsApi, modId);
                }

            // Midwinter Uniform
            if (_configuration.MidWinterUniformValue != Config.MidWinterUniformRV.Default)
                {
                    string MidWinterUniformFolder = "";
                    if (_configuration.MidWinterUniformValue == Config.MidWinterUniformRV.RiseMidwinterUniformRV)
                        {
                            MidWinterUniformFolder = "RiseMidwinterUniform";
                        }
                    else if (_configuration.MidWinterUniformValue == Config.MidWinterUniformRV.FurCoatUniformRV)
                        {
                            MidWinterUniformFolder = "FurCoatUniform";
                        }
                    BindAllFilesIn(Path.Combine("OptionalModFiles", "MidwinterUniform", MidWinterUniformFolder), modDir, criFsApi, modId);
                }

            // Summer Uniform
            if (_configuration.SummerUniformValue != Config.SummerUniformRV.Default)
                {
                    string SummerUniformFolder = "";
                    if (_configuration.SummerUniformValue == Config.SummerUniformRV.SummerUnifWhiteShirtRV)
                        {
                            SummerUniformFolder = "WhiteShirt";
                        }
                    else if (_configuration.SummerUniformValue == Config.SummerUniformRV.KotomoUniformRV)
                        {
                            SummerUniformFolder = "KotomoUniform";
                        }
                    BindAllFilesIn(Path.Combine("OptionalModFiles", "SummerUniform", SummerUniformFolder), modDir, criFsApi, modId);
                }

            // Summer casual
            if (_configuration.SummerDressValue != Config.SummerDressRV.Default)
                {
                    string SummerCasualFolder = "";
                    if (_configuration.SummerDressValue == Config.SummerDressRV.FuukaBlue)
                        {
                            SummerCasualFolder = "SummerDressBlue";
                        }
                    else if (_configuration.SummerDressValue == Config.SummerDressRV.FuukaWhite)
                        {
                            SummerCasualFolder = "SummerDressWhite";
                        }
                    else if (_configuration.SummerDressValue == Config.SummerDressRV.EikoCasualRV)
                        {
                            SummerCasualFolder = "EikoCasual";
                        }
                    else if (_configuration.SummerDressValue == Config.SummerDressRV.SummerCasualJacketRV)
                        {
                            SummerCasualFolder = "SummerCasualJacket";
                        }
                    else if (_configuration.SummerDressValue == Config.SummerDressRV.MitsuruUniformCasual)
                        {
                            SummerCasualFolder = "MitsuruSummerUniform";
                        }
                    BindAllFilesIn(Path.Combine("OptionalModFiles", "SummerCasualOutfit", SummerCasualFolder), modDir, criFsApi, modId);
                }

            // Loungewear
            if (_configuration.PajamasValue != Config.PajamasRV.Default)
                {
                    string PajamasFolder = "";
                    if (_configuration.PajamasValue == Config.PajamasRV.StarPajamasRV)
                        {
                            PajamasFolder = "StarPajamas";
                        }
                    BindAllFilesIn(Path.Combine("OptionalModFiles", "Loungewear", PajamasFolder), modDir, criFsApi, modId);
                }

            // Bustup
            // This is a placeholder for future recolors
            // Base = PT bustup not replaced
            if (_configuration.BustupValue != Config.BustupRV.Default)
                {
                    string BustupFolder = "";
                    string BustupSubFolder = "";
                    if (_configuration.PhantomSuitValue == Config.PhantomSuit.PureWhite)
                        {
                            BustupSubFolder = "Base";
                        }
                    else if (_configuration.PhantomSuitValue == Config.PhantomSuit.RedGold)
                        {
                            BustupSubFolder = "Base";
                        }
                    else if (_configuration.PhantomSuitValue == Config.PhantomSuit.Default)
                        {
                            BustupSubFolder = "BlackLeotard";
                        }
                    if (_configuration.BustupValue == Config.BustupRV.L7M3gya)
                        {
                        BustupFolder = "L7M3";
                        }
                    BindAllFilesIn(Path.Combine("OptionalModFiles", "Bustup", BustupFolder, BustupSubFolder), modDir, criFsApi, modId);
                }

            // EPIC colorful party panel
            if (_configuration.ColorPartyPanelRV)
            {
                    string PTPartyPanelFolder = "";
                    if (_configuration.PhantomSuitValue == Config.PhantomSuit.Default)
                        {
                            PTPartyPanelFolder = "BlackLeotard";
                        }
                    else if (_configuration.PhantomSuitValue == Config.PhantomSuit.PureWhite)
                        {
                            PTPartyPanelFolder = "PureWhite";
                        }
                    else if (_configuration.PhantomSuitValue == Config.PhantomSuit.RedGold)
                        {
                            PTPartyPanelFolder = "RedWhite";
                        }                    
                spdEmu.AddDirectory(Path.Combine(modDir, "OptionalModFiles", "EPICPartyPanel", PTPartyPanelFolder, "SPD"));
            }

            // Menu artworks
            /*if (_configuration.HeroTexValue == Config.HeroTexRV.NeptuneRV)
                BindAllFilesIn(Path.Combine("OptionalModFiles", "Menu", "Neptune"), modDir, criFsApi, modId);*/

            // No AOA portrait
            if (_configuration.AOAValue == Config.NoAOAportrait.NoAOA || _configuration.AOAValue == Config.NoAOAportrait.NoAOASmug)
            {
                string AOAFolder = _configuration.AOAValue == Config.NoAOAportrait.NoAOA ? "NoAoAPortrait" : "SmugAoA";
                BindAllFilesIn(Path.Combine("OptionalModFiles", AOAFolder), modDir, criFsApi, modId);
            }
            
            // Lawson Outfit
            if (_configuration.LawsonRV)
                BindAllFilesIn(Path.Combine("OptionalModFiles", "Lawson"), modDir, criFsApi, modId);

            // Workout outfit
            if (_configuration.TracksuitValue != Config.TracksuitRV.Default)
                {
                    string TracksuitFolder = "";
                    if (_configuration.TracksuitValue == Config.TracksuitRV.BlackTracksuit)
                        {
                            TracksuitFolder = "BlackTracksuit";
                        }
                    else if (_configuration.TracksuitValue == Config.TracksuitRV.ConceptArtTracksuit)
                        {
                            TracksuitFolder = "TracksuitConceptArt";
                        }
                    else if (_configuration.TracksuitValue == Config.TracksuitRV.TamayoGym)
                        {
                            TracksuitFolder = "TamayoOutfit";
                        }
                    BindAllFilesIn(Path.Combine("OptionalModFiles", "WorkoutOutfit", TracksuitFolder), modDir, criFsApi, modId);
                } 

            // Student ID
            if (_configuration.StudentIDValue != Config.StudentIDRV.Default)
                {
                    string StudentIDFolder = "";
                    if (_configuration.StudentIDValue == Config.StudentIDRV.PonytailRibbon)
                        {
                            StudentIDFolder = "PonytailRibbon";
                        }
                    else if (_configuration.StudentIDValue == Config.StudentIDRV.PonytailHairTie)
                        {
                            StudentIDFolder = "PonytailHairTie";
                        }
                    else if (_configuration.StudentIDValue == Config.StudentIDRV.PonytailHairDown)
                        {
                            StudentIDFolder = "PonytailHairDown";
                        }
                    BindAllFilesIn(Path.Combine("OptionalModFiles", "StudentID", StudentIDFolder), modDir, criFsApi, modId);
                }

            // AOA Shard
            // This is a placeholder for future recolors
            // Also replaces the wanted artwork
            if (_configuration.AOAShardGyaValue != Config.AOAShardGya.Default)
                {
                    string AOAShardFolder = "";
                    string AOAShardSubFolder = "";
                    if (_configuration.AOAShardGyaValue == Config.AOAShardGya.AOAShardL7M3gya)
                        {
                        AOAShardFolder = "L7M3";
                        }        
                    /*if (_configuration.PhantomSuitValue == Config.PhantomSuit.PureWhite)
                        {
                            AOAShardSubFolder = "PureWhite";
                        }
                    else if (_configuration.PhantomSuitValue == Config.PhantomSuit.RedGold)
                        {
                            AOAShardSubFolder = "RedWhite";
                        }
                    else if (_configuration.PhantomSuitValue == Config.PhantomSuit.Default)
                        {
                            AOAShardSubFolder = "BlackLeotard";
                        }*/
                    BindAllFilesIn(Path.Combine("OptionalModFiles", "AOAShard", AOAShardFolder, "BlackLeotard"), modDir, criFsApi, modId);
                }

            // Pink background AOA Shard
            // Placeholder for future recolors
            if (_configuration.AOAShardRV)
                {
                    string AOAShardFolder2 = "Base";
                    string AOAShardSubFolder2 = "";
                    if (_configuration.PhantomSuitValue == Config.PhantomSuit.PureWhite)
                        {
                            AOAShardSubFolder2 = "PureWhite";
                        }
                    else if (_configuration.PhantomSuitValue == Config.PhantomSuit.RedGold)
                        {
                            AOAShardSubFolder2 = "RedWhite";
                        }
                    else if (_configuration.PhantomSuitValue == Config.PhantomSuit.Default)
                        {
                            AOAShardSubFolder2 = "BlackLeotard";
                        }
                    if (_configuration.AOAShardGyaValue == Config.AOAShardGya.AOAShardL7M3gya)
                        {
                        AOAShardFolder2 = "L7M3";
                        AOAShardSubFolder2 = "BlackLeotard";                        
                        }                  
                    BindAllFilesIn(Path.Combine("OptionalModFiles", "PinkAOAShard", AOAShardFolder2, AOAShardSubFolder2), modDir, criFsApi, modId);
                }

            // Cutin
            if (_configuration.CutinGyaValue != Config.CutinGya.Default)
                {
                    string CutinFolder = "";
                    if (_configuration.CutinGyaValue == Config.CutinGya.CutinL7M3gya)
                        {
                        CutinFolder = "L7M3";
                        }        
                    BindAllFilesIn(Path.Combine("OptionalModFiles", "Cutin", CutinFolder), modDir, criFsApi, modId);
                }

            // Pink background cutin
            if (_configuration.CutinRV)
                {
                    string CutinFolder2 = "Base";
                    if (_configuration.CutinGyaValue == Config.CutinGya.CutinL7M3gya)
                        {
                        CutinFolder2 = "L7M3";
                        }     
                    BindAllFilesIn(Path.Combine("OptionalModFiles", "PinkCutin", CutinFolder2), modDir, criFsApi, modId);
                }

    }

    private static void BindAllFilesIn(string subPathRelativeToModDir, string modDir, ICriFsRedirectorApi criFsApi, string modId)
    {
        var absoluteFolder = Path.Combine(modDir, subPathRelativeToModDir);
        if (!Directory.Exists(absoluteFolder)) return;
        foreach (var file in Directory.EnumerateFiles(absoluteFolder, "*", SearchOption.AllDirectories))
            criFsApi.AddBind(file, Path.GetRelativePath(absoluteFolder, file).Replace(Path.DirectorySeparatorChar, '/'), modId);
    }

    #region Standard Overrides
    public override void ConfigurationUpdated(Config configuration)
    {
        // Apply settings from configuration.
        // ... your code here.
        _configuration = configuration;
        _logger.WriteLine($"[{_modConfig.ModId}] Config Updated: Applying");
    }
    #endregion

    #region For Exports, Serialization etc.
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.
    public Mod() { }
#pragma warning restore CS8618
    #endregion
}
}