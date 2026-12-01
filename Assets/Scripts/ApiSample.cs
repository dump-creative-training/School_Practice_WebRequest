using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

public class ApiSample : MonoBehaviour
{
    private async Task Start()
    {
        Post post = await GetPost(1);
        Debug.Log($"Post Title: {post.title}, Body: {post.body}");

        Post newPost = await CreatePost("OriginalPost", "Message");
        Debug.Log($"Create Post Title: {newPost.title}, Body: {newPost.body}");
    }

    private async Task<Post> CreatePost(string title, string body)
    {
        Post newPost = new Post { userId = 1, title = title, body = body };
        string json = JsonUtility.ToJson(newPost);

        string url = "https://jsonplaceholder.typicode.com/posts";
        using UnityWebRequest req = UnityWebRequest.Post(url, json, "application/json");

        UnityWebRequestAsyncOperation op = req.SendWebRequest();
        while (!op.isDone)
        {
            await Task.Yield();
        }

        if (req.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError(req.error);
            return null;
        }

        return JsonUtility.FromJson<Post>(req.downloadHandler.text);
    }

    private async Task<Post> GetPost(int postId)
    {
        string url = "https://jsonplaceholder.typicode.com/posts/" + postId;
        using UnityWebRequest req = UnityWebRequest.Get(url);

        UnityWebRequestAsyncOperation op = req.SendWebRequest();
        while (!op.isDone)
        {
            await Task.Yield();
        }

        if (req.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError(req.error);
            return null;
        }

        return JsonUtility.FromJson<Post>(req.downloadHandler.text);
    }
}


