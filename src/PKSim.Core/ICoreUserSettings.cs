using System.Collections.Generic;
using PKSim.Core.Model;
using OSPSuite.Core.Domain;

namespace PKSim.Core
{
   /// <summary>
   ///    User specific settings influencing the model creation in any ways
   /// </summary>
   public interface ICoreUserSettings : OSPSuite.Core.ICoreUserSettings
   {
      /// <summary>
      ///    Name of default species that should be used throughout the program for default initialization
      /// </summary>
      string DefaultSpecies { get; set; }

      /// <summary>
      ///    Name of default population in the default species
      /// </summary>
      string DefaultPopulation { get; set; }

      /// <summary>
      ///    Absolute tolerance used by default in  a simulation
      /// </summary>
      double AbsTol { get; set; }

      /// <summary>
      ///    Absolute tolerance used by default in  a simulation
      /// </summary>
      double RelTol { get; set; }

      /// <summary>
      ///    Default name use for lipophilicity alternatives
      /// </summary>
      string DefaultLipophilicityName { get; set; }

      /// <summary>
      ///    Default name used for fraction unbound alternatives
      /// </summary>
      string DefaultFractionUnboundName { get; set; }

      /// <summary>
      ///    Default name used for solubility alternatives
      /// </summary>
      string DefaultSolubilityName { get; set; }

      /// <summary>
      ///    Returns the default settings or null if not found
      /// </summary>
      OutputSelections OutputSelections { get; set; }
      
      /// <summary>
      ///    Default population analysis type used when starting a population
      /// </summary>
      PopulationAnalysisType DefaultPopulationAnalysis { get; set; }

      /// <summary>
      ///    Path of the template database containing the template building block
      /// </summary>
      string TemplateDatabasePath { get; set; }

      /// <summary>
      ///    If <c>true</c>, every parameter that can be varied (and not only the ones flagged as variable in a population)
      ///    is available for selection as user defined variability. Default is <c>false</c>
      /// </summary>
      bool ShowAllVariableParametersInUserDefinedVariability { get; set; }

      IReadOnlyList<TemplateSource> TemplateSources { get; }

      void AddTemplateSource(TemplateSource templateSource);

      void RemoveTemplateSource(TemplateSource templateSource);

      void ClearTemplateSources();
   }
}