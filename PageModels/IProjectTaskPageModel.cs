using CommunityToolkit.Mvvm.Input;
using TrustLayer_Africa.Models;

namespace TrustLayer_Africa.PageModels
{
    public interface IProjectTaskPageModel
    {
        IAsyncRelayCommand<ProjectTask> NavigateToTaskCommand { get; }
        bool IsBusy { get; }
    }
}