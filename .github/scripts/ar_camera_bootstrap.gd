extends Node

# Camera passthrough for Android devices. This is a camera background prototype,
# not ARCore world tracking or plane anchoring.
var _rear_feed: CameraFeed

func _ready() -> void:
    call_deferred("_start_camera_background")

func _start_camera_background() -> void:
    while get_tree().current_scene == null:
        await get_tree().process_frame

    if OS.has_feature("android"):
        var granted: bool = OS.request_permissions()
        if not granted:
            push_warning("Camera permission was not granted. Returning to the normal 3D background.")
            return

    CameraServer.monitoring_feeds = true

    if CameraServer.get_feed_count() == 0:
        await get_tree().create_timer(2.0).timeout

    for feed in CameraServer.feeds():
        if feed.get_position() == CameraFeed.FEED_BACK:
            _rear_feed = feed
            break

    if _rear_feed == null and CameraServer.get_feed_count() > 0:
        _rear_feed = CameraServer.get_feed(0)

    if _rear_feed == null:
        push_warning("No Android camera feed was exposed by this device.")
        return

    _rear_feed.feed_is_active = true
    await get_tree().process_frame

    var scene: Node = get_tree().current_scene
    var world_env := scene.find_child("WorldEnvironment", true, false) as WorldEnvironment
    if world_env == null:
        world_env = WorldEnvironment.new()
        world_env.name = "CameraWorldEnvironment"
        scene.add_child(world_env)

    var camera_environment := Environment.new()
    camera_environment.background_mode = Environment.BG_CAMERA_FEED
    camera_environment.camera_feed_id = _rear_feed.get_id()
    world_env.environment = camera_environment

    print("SADRA AR BATTLE: rear camera background enabled.")
