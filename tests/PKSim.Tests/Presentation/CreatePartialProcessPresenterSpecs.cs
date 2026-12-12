using System.Collections.Generic;
using OSPSuite.BDDHelper;
using OSPSuite.BDDHelper.Extensions;
using FakeItEasy;
using PKSim.Core.Model;
using PKSim.Core.Repositories;
using PKSim.Core.Services;

using PKSim.Presentation.DTO.Compounds;
using PKSim.Presentation.DTO.Mappers;
using PKSim.Presentation.Presenters.Compounds;
using PKSim.Presentation.Presenters.Parameters;
using PKSim.Presentation.Views.Compounds;
using OSPSuite.Core.Domain;

namespace PKSim.Presentation
{
   public abstract class concern_for_CreatePartialProcessPresenter : ContextSpecification<ICreatePartialProcessPresenter>
   {
      protected ICreateEnzymaticProcessView _view;
      protected ICompoundProcessTask _compoundProcessTask;
      protected ICompoundProcessToCompoundProcessDTOMapper _processMapper;
      protected IPartialProcessToPartialProcessDTOMapper _partialProcessMapper;
      private IParametersByGroupPresenter _parameterEditPresenter;
      private IUsedMoleculeRepository _usedMoleculeRepository;
      private ISpeciesRepository _speciesRepository;
      protected Compound _compound;
      protected List<CompoundProcess> _allProcessTemplates;
      private IBuildingBlockRepository _buildingBlockRepository;

      protected override void Context()
      {
         _view = A.Fake<ICreateEnzymaticProcessView>();
         _compoundProcessTask = A.Fake<ICompoundProcessTask>();
         _processMapper = A.Fake<ICompoundProcessToCompoundProcessDTOMapper>();
         _partialProcessMapper = A.Fake<IPartialProcessToPartialProcessDTOMapper>();
         _parameterEditPresenter = A.Fake<IParametersByGroupPresenter>();
         _usedMoleculeRepository = A.Fake<IUsedMoleculeRepository>();
         _speciesRepository = A.Fake<ISpeciesRepository>();
         _buildingBlockRepository = A.Fake<IBuildingBlockRepository>();
         _compound = new Compound();
         _allProcessTemplates = new List<CompoundProcess>();
         sut = new CreateEnzymaticProcessPresenter(_view, _compoundProcessTask, _processMapper, _partialProcessMapper, _parameterEditPresenter, _usedMoleculeRepository, _speciesRepository, _buildingBlockRepository);
      }
   }

   public class When_changing_the_process_type_of_the_created_partial_process : concern_for_CreatePartialProcessPresenter
   {
      private EnzymaticProcess _template1;
      private EnzymaticProcess _template2;
      private PartialProcessDTO _process1DTO;
      private PartialProcessDTO _process2DTO;
      private EnzymaticProcessDTO _enzymaticPartialProcessDTO;

      protected override void Context()
      {
         base.Context();
         _template1 = new EnzymaticProcess().WithName("Proc1");
         _template1.InternalName = "Proc1";
         _template1.MetaboliteName = "META";
         _template2 = new EnzymaticProcess().WithName("Proc2");
         _template2.InternalName = "Proc2";
         _allProcessTemplates.AddRange(new[] {_template1, _template2});
         _process1DTO = new PartialProcessDTO(_template1)
         {
            MoleculeName = "Protein",
            DataSource = "Lab"
         };
         _process2DTO = new PartialProcessDTO(_template2);

         A.CallTo(() => _compoundProcessTask.CreateProcessFromTemplate<CompoundProcess>(_template1, _compound)).Returns(_template1);
         A.CallTo(() => _compoundProcessTask.CreateProcessFromTemplate<CompoundProcess>(_template2, _compound)).Returns(_template2);
         A.CallTo(() => _processMapper.MapFrom(_template1)).Returns(_process1DTO);
         A.CallTo(() => _processMapper.MapFrom(_template2)).Returns(_process2DTO);
         A.CallTo(() => _partialProcessMapper.MapFrom(_template1, _compound)).Returns(_process1DTO);
         A.CallTo(() => _partialProcessMapper.MapFrom(_template2, _compound)).Returns(_process2DTO);
         sut.CreateProcess(_compound, _allProcessTemplates);

         A.CallTo(() => _view.BindTo(A<EnzymaticProcessDTO>._))
            .Invokes(x => _enzymaticPartialProcessDTO = x.GetArgument<EnzymaticProcessDTO>(0));

      }

      protected override void Because()
      {
         sut.ChangeProcessType(_process2DTO);
      }

      [Observation]
      public void should_not_reset_the_name_and_protein_entered_by_the_user()
      {
         _process2DTO.MoleculeName.ShouldBeEqualTo("Protein");
         _process2DTO.DataSource.ShouldBeEqualTo("Lab");
      }
      
      [Observation]
      public void should_not_reset_the_name_of_the_metabolite()
      {
         _enzymaticPartialProcessDTO.Metabolite.ShouldBeEqualTo(_template1.MetaboliteName);
      }
   }

   public abstract class concern_for_CreatePartialProcessPresenter_with_species_dependent_templates : concern_for_CreatePartialProcessPresenter
   {
      protected Species _human;
      protected Species _dog;
      protected Species _rat;
      protected EnzymaticProcessWithSpecies _speciesDependentTemplate1;
      protected EnzymaticProcessWithSpecies _speciesDependentTemplate2;
      protected EnzymaticProcess _speciesIndependentTemplate;
      protected PartialProcessDTO _speciesDependentProcess2DTO;
      protected PartialProcessDTO _speciesIndependentProcessDTO;

      protected override void Context()
      {
         base.Context();
         _human = new Species().WithName("Human").WithId("Human");
         _dog = new Species().WithName("Dog").WithId("Dog");
         _rat = new Species().WithName("Rat").WithId("Rat");

         _speciesDependentTemplate1 = new EnzymaticProcessWithSpecies {InternalName = "Proc1", Species = _human};
         _speciesDependentTemplate2 = new EnzymaticProcessWithSpecies {InternalName = "Proc2", Species = _dog};
         _speciesIndependentTemplate = new EnzymaticProcess {InternalName = "Proc3"};
         var templates = new[] {_speciesDependentTemplate1, _speciesDependentTemplate2, _speciesIndependentTemplate};
         _allProcessTemplates.AddRange(templates);

         _speciesDependentProcess2DTO = new PartialProcessDTO(_speciesDependentTemplate2);
         _speciesIndependentProcessDTO = new PartialProcessDTO(_speciesIndependentTemplate);

         foreach (var template in templates)
         {
            var dto = new PartialProcessDTO(template);
            A.CallTo(() => _compoundProcessTask.CreateProcessFromTemplate(A<CompoundProcess>.That.IsSameAs(template), _compound)).Returns(template);
            A.CallTo(() => _processMapper.MapFrom(A<CompoundProcess>.That.IsSameAs(template))).Returns(dto);
            A.CallTo(() => _partialProcessMapper.MapFrom(A<PartialProcess>.That.IsSameAs(template), _compound)).Returns(dto);
         }

         A.CallTo(() => _compoundProcessTask.SetSpeciesForProcess(A<CompoundProcess>._, A<Species>._))
            .Invokes(x => x.GetArgument<CompoundProcess>(0).Species = x.GetArgument<Species>(1));

         sut.CreateProcess(_compound, _allProcessTemplates);
      }
   }

   public class When_changing_the_process_type_after_a_species_was_selected : concern_for_CreatePartialProcessPresenter_with_species_dependent_templates
   {
      protected override void Context()
      {
         base.Context();
         sut.SpeciesChanged(_rat);
      }

      protected override void Because() => sut.ChangeProcessType(_speciesDependentProcess2DTO);

      [Observation]
      public void should_keep_the_species_selected_by_the_user() => _speciesDependentTemplate2.Species.ShouldBeEqualTo(_rat);
   }

   public class When_changing_the_process_type_to_a_species_independent_process_and_back_after_a_species_was_selected : concern_for_CreatePartialProcessPresenter_with_species_dependent_templates
   {
      protected override void Context()
      {
         base.Context();
         sut.SpeciesChanged(_rat);
      }

      protected override void Because()
      {
         sut.ChangeProcessType(_speciesIndependentProcessDTO);
         sut.ChangeProcessType(_speciesDependentProcess2DTO);
      }

      [Observation]
      public void should_not_set_a_species_in_the_species_independent_process() => _speciesIndependentTemplate.Species.ShouldBeNull();

      [Observation]
      public void should_keep_the_species_selected_by_the_user() => _speciesDependentTemplate2.Species.ShouldBeEqualTo(_rat);
   }

   public class When_changing_the_process_type_without_having_selected_a_species : concern_for_CreatePartialProcessPresenter_with_species_dependent_templates
   {
      protected override void Because() => sut.ChangeProcessType(_speciesDependentProcess2DTO);

      [Observation]
      public void should_use_the_default_species_of_the_selected_process_type() => _speciesDependentTemplate2.Species.ShouldBeEqualTo(_dog);
   }
}