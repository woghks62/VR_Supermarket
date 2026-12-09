using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class ExclusiveSocketInteractor : XRSocketInteractor
{
    public override bool CanHover(IXRHoverInteractable interactable)
    {
        // 부모의 기본 조건 체크 + 이미 다른 곳에 선택(Select)되어 있는지 확인
        return base.CanHover(interactable) && !IsAlreadySelectedElsewhere(interactable);
    }

    public override bool CanSelect(IXRSelectInteractable interactable)
    {
        // 부모의 기본 조건 체크 + 이미 다른 곳에 선택(Select)되어 있는지 확인
        return base.CanSelect(interactable) && !IsAlreadySelectedElsewhere(interactable);
    }

    private bool IsAlreadySelectedElsewhere(IXRInteractable interactable)
    {
        if (interactable is IXRSelectInteractable selectInteractable)
        {
            // 현재 이 오브젝트를 선택 중인 모든 Interactor 확인
            foreach (var interactor in selectInteractable.interactorsSelecting)
            {
                // 나 자신이 아니면서, 상대방도 XRSocketInteractor인 경우에만 무시
                if (interactor != (IXRSelectInteractor)this && interactor is XRSocketInteractor)
                {
                    return true;
                }
            }
        }
        return false;
    }
}