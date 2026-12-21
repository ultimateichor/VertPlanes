using UnityEngine;

using UnityEngine.XR.ARFoundation;

using UnityEngine.XR.ARSubsystems;
public class ARImageController : MonoBehaviour

{

    public ARTrackedImageManager trackedImageManager; //creates a reference to the component responsible for detecting/tracking the targeted image

    public GameObject characterPrefab; //creates a reference to the TrackedImageContent. This contains the Mixamo character 
    void OnEnable()

    {

        trackedImageManager.trackablesChanged.AddListener(OnTrackedImagesChanged); //

    }
    void OnDisable()

    {

        trackedImageManager.trackablesChanged.RemoveListener(OnTrackedImagesChanged); //

    }
    void OnTrackedImagesChanged(

        ARTrackablesChangedEventArgs<ARTrackedImage> args)

    {

        foreach (ARTrackedImage trackedImage in args.added)

        {

            Debug.Log("New image detected: " + trackedImage.referenceImage.name);


            GameObject character = Instantiate(

                characterPrefab,

                trackedImage.transform

            );


            character.transform.localPosition = Vector3.zero;

            character.transform.localRotation = Quaternion.identity;

        }

    }



}


