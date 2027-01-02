# SekaiVL 虚拟演唱会播放器 · 远程控制说明（给 AI 助手）

你正在通过 HTTP 控制用户电脑上一台正在运行的「SekaiVL」虚拟演唱会播放器（《世界计划》虚拟演唱会的重放器，版本 {{VERSION}}）。
你可以：进入演出、播放和跳转、摆机位（含虚化和对焦）、无损编辑镜头关键帧（运镜）、无渲染高速导出角色 19 点姿态与舞台事件、截图、批量取角色位置、缓存可复用音频与录制视频。
这些接口只能操作这个播放器，不能执行命令，也不能读写它自己输出以外的文件。录好的视频留在用户电脑上，接口不会把视频传回给你。

## 1. 怎么调用

- 地址：`{{BASE}}`
- 令牌：`{{TOKEN}}`。放在请求头 `Authorization: Bearer {{TOKEN}}` 里，或者加在地址后面 `?token={{TOKEN}}`，两种方式都可以。
- 调用工具：`POST {{BASE}}/api/<工具名>`，请求体是参数组成的 JSON 对象；没有参数可以不带请求体。
- 只能发 GET 的环境：`GET {{BASE}}/api/<工具名>?token={{TOKEN}}&参数=值`。值按 JSON 解析：数字、`true`/`false`、`[1,2,3]` 这样的数组都可以，解析不了的当作字符串；数组和对象需要 URL 编码。GET 和 POST 效果相同。
- 成功时返回：`{"ok":true,"tool":"…","result":{…},"message":"…","image":"…"}`
  - `result`：结构化结果。
  - `message`：给人看的说明。有的工具只返回 result 和 message 其中之一。
  - `image`：只有截图会返回，是图片地址，里面已经带了令牌，直接 GET 就能拿到 JPG。
- 失败时返回：`{"ok":false,"error":"…"}`，error 会写明原因和下一步怎么做。新扩展接口还会附带稳定的机器可读 `error_code`（如 `INVALID_ARGUMENT`、`INVALID_RANGE`、`READ_ONLY_VIOLATION`、`INVALID_KEY`、`SESSION_MISMATCH`、`REVISION_CONFLICT`、`OUTSIDE_RANGE_CHANGED`、`BACKUP_EXISTS`、`WORKFILE_CORRUPTED`、`TIMELINE_DRAGGING`、`AUDIO_CACHE_NOT_FOUND`、`AUDIO_CACHE_MISMATCH`、`EXPORTER_BUSY`、`RECORDER_BUSY`、`CONTACT_SHEET_BUSY`、`VR_ACTIVE`、`NOT_READY`、`NOT_SEEKABLE`、`NOT_RUNNING`、`SAVE_FAILED`）和可选 `details`。HTTP 状态码含义：
  - 400：参数不对
  - 401：令牌不对
  - 404：没有这个工具、音频缓存不存在，或者图片已过期
  - 409：当前状态不允许，比如正在录制/导出/拼图、版本令牌或演出来源冲突、邻镜受影响、工作文件损坏、备份重名、音频缓存不匹配
  - 500：备份或原子写盘失败（内存未改变）
  - 504：超时
- 播放器一次只执行一个工具，单次调用最长 120 秒。客户端的超时请设到 180 秒以上。
- 批量调用：`POST {{BASE}}/api/batch`，请求体 `{"calls":[{"tool":"…","args":{…}}, …],"stop_on_error":true}`。最多 200 个，按顺序执行，返回 `{"ok":…,"done":n,"results":[每个调用的返回]}`。网络慢时尽量用它。
- 每个工具参数的 JSON Schema：`GET {{BASE}}/tools`，不需要令牌。
- 本说明：`GET {{BASE}}/help`，不需要令牌；若附带正确的 `?token=`，下面例子里的令牌会自动填好。

curl 例子：
```
curl -s {{BASE}}/help
curl -s -X POST {{BASE}}/api/status -H "Authorization: Bearer {{TOKEN}}" -H "Content-Type: application/json" -d '{"include":["capabilities","capture_context"]}'
curl -s -X POST {{BASE}}/api/screenshot -H "Authorization: Bearer {{TOKEN}}" -H "Content-Type: application/json" -d '{"time":120.5}'
curl -s "{{BASE}}/api/characters?token={{TOKEN}}&start=120&end=124&step=0.5"
```

Python 例子：
```python
import json, urllib.request, urllib.error
BASE, TOKEN = "{{BASE}}", "{{TOKEN}}"
def call(tool, **args):
    req = urllib.request.Request(f"{BASE}/api/{tool}", data=json.dumps(args).encode(),
                                 headers={"Authorization": "Bearer " + TOKEN, "Content-Type": "application/json"})
    try:
        with urllib.request.urlopen(req, timeout=180) as r:
            return json.load(r)
    except urllib.error.HTTPError as e:
        return json.load(e)          # {"ok": false, "error": "...", "error_code": "..."}
print(call("status", include=["capabilities", "capture_context"]))
```

## 2. 约定

- **时间**：旧接口（`playback`、`screenshot`、`characters`、`record.start/end`、`keyframes` 旧版 `set/add/update`）单位是秒，从演出开头算起（开场倒计时是负数）。新精确接口（`status.capture_context`、`keyframes` 无损扩展、`export_poses`、`frame_origin_ms`）统一使用相对演出起点（`Clock.StartMs`）的**整数毫秒（`ms`）**，区间采用**左闭右开 `[start_ms, end_ms)`**。
- **坐标**：单位米，Unity 左手坐标系，y 轴向上，人物站在舞台中央附近，头高约 1.2–1.5 米。
  - **不同演出的舞台朝向不同，不要把观众席写死在某一侧**：
    - 普通虚拟演唱会（VL，`front_yaw_deg = 0`）：舞台中心在原点附近，观众席在 `-z` 方向，从观众席看过去 `+x` 在右手边。
    - 反向舞台 / 连线直播（`front_yaw_deg = 180`）：观众席在 `+z` 方向，从观众席看过去 `-x` 在右手边。
  - 进入演出后**始终以 `status {"include":["capture_context"]}` 返回的 `stage` 基底**（`center_m`、`up`、`toward_audience`、`audience_right`、`front_yaw_deg`）为准。
- **fov**：垂直视角，单位度，范围 10–110。
- **roll**：单位度。正值时画面里的景物顺时针转（地平线右低左高）。旧版自由相机与旧 `camera` / `keyframes.set/add/update` 限制在 -45 到 45；新版无损接口（`keyframes.list(format:"lossless")`、`patch_range`、`record.keyframes`）保留连续原始角度（不截断 ±45°）。
- **角色**：编号 n 从 1 开始，和界面上一致。status 的 cast 给出每个编号对应的 id 和名字。follow（看向）、track（跟拍）、member（练习成员）为 0 表示不用。
- **画面像素**：head_px 以左上角为原点，x 向右、y 向下，按请求的 width 和当前画面的宽高比计算。为 null 表示不在画面里。
- **facing**：比较角色脸的朝向和指向镜头的方向。front 表示正脸对镜头，side 是侧脸，back 是背影；facing_dot 是两者的点积，范围 -1 到 1。
- 录制期间只能调用 `status` 和 `record {"action":"cancel"}`；姿态导出期间与 `record` 互斥，可调用 `status`、`export_poses {"action":"status"}` 和 `export_poses {"action":"cancel"}`。

## 3. 推荐流程（以给一首歌设计运镜为例）

- **工作流程（以给一首歌设计运镜为例）**：
  1. 调用 `status {"include":["capabilities","capture_context"]}`，记下 `capture_context` 中的 `source_id`、`version_token`、`timeline_revision` 与 `stage` 坐标基底。
  2. 用 `export_poses` 无渲染高速导出 19 点姿态与 `events.jsonl`（header 已直接包含 `stage` 基底），并录一次可复用音频缓存 `record {"format":"wav","save_audio_cache":true}`。
  3. 反复用 `contact_sheet`（`render_mode:"seek_still"`，用于机位/构图/边距核验）与 `record`（传 `audio_cache_id` + 临时内联 `keyframes` + `frame_origin_ms`）做零污染预演对比。
  4. 安全无损写入用户运镜：
     - 先用 `keyframes {"action":"list","format":"lossless","range_ms":[起点ms,终点ms],"neighbors":2}` 读取原区间、邻帧与 `version_token`。
     - 用 `keyframes {"action":"patch_range","expected_version_token":"…","range_ms":[起点ms,终点ms],"keyframes":[…],"dry_run":true}` 只读预演并核对 `outside_pose_changes` 和 `conflicts`。
     - 确认 `can_apply:true` 后调用 `keyframes {"action":"patch_range","expected_version_token":"…","expected_source_id":"…","range_ms":[起点ms,终点ms],"keyframes":[…],"dry_run":false,"backup_name":"备份-…","use_keyframes":true}`，先做非覆盖备份再原子落盘，产生恰好 1 步可撤销记录。

## 4. 工具

### status `{include?}`
不传参数时与旧版完全一致。可传 `include: ["capabilities", "capture_context"]`（未知项自动忽略），在列表页、加载中、演出里和录制中均可安全调用：
- `capabilities`：`{contract_version, camera_api, lossless_keyframes, patch_range, seekable, final_pose, export_poses, audio_cache, temp_keyframes_record, stage_events, contact_sheet, preview, same_keyframe_ms, min_keyframe_spacing_ms, replays_isolated}`（启动时可加 `-replays-sandbox` 或 `-replays-dir <绝对路径>` 隔离用户存档与 `VLResume` 偏好）。
- `capture_context`：未就绪时返回 `{contract_version, ready:false, source_id:null, mode:null, version_token:null, timeline_revision:null, replays_isolated}`；演出就绪时返回 `source_id`、`mode`、`version_token`、`timeline_revision`、`timeline_load_state`、`clock`（相对 `StartMs` 的毫秒 `time_ms`/`duration_ms` 及 `start_ms`/`end_ms`/`simulation_fps`/`frame_ms`）、`chapter`、`track`、`stage`（`center_m`/`up`/`toward_audience`/`audience_right`/`front_yaw_deg`）、`camera_full`（单精度 `position_m`/`rotation_xyzw`/`roll_deg`/`fov_y_deg`/`dof`/`focus`/`focus_distance_m`/`near_m`/`far_m`/`aspect`）、`view` 和 `cast`。
基础返回内容按所在页面不同：
- 每个页面都有 `update {current,latest,newer,page,state,auto}`：程序启动时（一天最多一次，可在设置里关）查 GitHub 上 StarMoe-org 的最新发布，newer 为 true 表示有新版本。
- 在列表页：`screen`、`busy`、`message`、`progress`。
- 在演出里：
  - `phase`
  - `live {id,name}`
  - `time`、`duration`、`paused`、`speed`
  - `chapters [{index,label,start,end,current}]`
  - `characters`（人数）
  - `cast [{n,id,name,shown?}]`（`shown` 为 false 是这时不在台上）
  - `camera {position,forward,fov,dof,focus,focus_distance,follow,keyframes,use_keyframes,track,track_view?,track_distance?}`
  - `practice {mirror,loop {enabled,active,gap,start,end},counting_down,bookmarks [{index,time,label}],member,solo,cast,stickers,has_stickers,effects,hidden_renderers,blur,blur_removed,blur_now,map,window}`
  - `quality {active,output_size,render_size}`
  - `recorder {busy,stage,progress,status,last_result,last_output,last_ok,audio_cache_id?,audio_reused?,requested_range_ms?,effective_cache_range_ms?,frame_range?,first_live_us?,last_live_us?}`

### list_lives `{query?, limit?=30}`
返回 `{total, shown, lives:[{id, name, setlist:[…]}]}`。query 可以是名称或编号的一部分。

### enter_live `{id, audience?=true}` / exit_live `{}`
进入或退出演出，调用后立刻返回，用 status 查看进度。

### playback `{action, time?, value?}`
action 可选：
- play、pause
- seek：跳到 `time`
- speed：倍速 `value`，只能是 0.25、0.5、0.75、1 或 2（不是 1 时没有声音）
- step：逐帧，`value` 为 ±1
- chapter：跳到章节，`value` 是章节序号

返回 `{time, paused, speed, chapter}`。

### camera `{preset?, position?, look_at?, fov?, roll?, dof?, focus?, focus_distance?, follow?, use_keyframes, track?, track_view?, track_distance?}`
直接摆当前机位。preset 可选 front、close、high、left、right。
- 改机位会关掉关键帧机位，除非同时传 `use_keyframes:true`。
- 只传 `{"use_keyframes":true}` 就是打开关键帧机位。
- `follow`：镜头看向第 n 个角色，只转向、不移动。
- `dof`：自由镜头的虚化（景深强度），0–100，0 为关闭。`focus`：0 自动（看向或跟拍的角色，没有就取最靠近画面中央的），n 第 n 个角色，-1 手动；`focus_distance`：手动对焦距离（米，0.5–50），只给它就转为手动。practice 的 `blur` 关掉时虚化也不显示。
- `track`：跟拍第 n 个角色（0 停止，机位留在原处）。镜头随这个角色在舞台上移动，方向固定、不随角色转身：`track_view` 为 front（从观众席方向，面对面看脸）、back（在身后，和角色同一朝向）、left、right、top（俯视），`track_distance` 为距离（米，1.5–20，默认 5）。开始跟拍时视角设为 40°，同时给的 fov 优先。用手绕着转过之后，再给一次 track_view（同一个也行）会转回这个方向本来的角度。给 preset、position 或 look_at 会停止跟拍。

返回当前机位。

### keyframes `{action, …}`
编辑用户的镜头关键帧（运镜）。旧 action 均返回 `keyframes`（每项 `{index,time,ease,position,forward,fov,roll,dof,focus,focus_distance,follow}`）、`use_keyframes`、`can_undo`、`can_redo`、`schemes`。

各 action：
- `list`：只读。
  - **旧格式**（不传 `format`/`range_ms`/`neighbors`）：返回全量四舍五入列表（供兼容旧脚本）。注意旧 `list → set` 会舍入位置/朝向并把显式 `roll` 限制到 ±45°，编辑含大角度滚转或局部修改时请改用下面的无损接口。
  - **无损区间扩展**：`{action:"list", format:"lossless", range_ms?:[start_ms, end_ms), neighbors?:0..8}`。严格只读（禁止混入 `use_keyframes` 等变更参数，否则报 `400 READ_ONLY_VIOLATION`）。返回 `source_id`、`version_token`、`revision`、`total`、`count_in_range`、单精度无损关键帧 `{index, time_ms, position_m, rotation_xyzw, fov_y_deg, roll_deg, dof, focus, focus_distance_m, follow, ease}`，以及区间外 `read_only_neighbors` / `read_only_neighbors_ms`。
- `patch_range`：**无状态区间替换**（默认 `dry_run:true` 只读预演，`dry_run:false` 原子备份并落盘提交）。
  - 请求：`{action:"patch_range", range_ms:[start_ms, end_ms), keyframes:[…], dry_run?:true, expected_version_token?:"…", expected_revision?:n, expected_source_id?:"…", backup_name?:"…", use_keyframes?:bool, allow_outside_changes?:false}`。
  - 每条无损帧支持 `{time_ms, position_m, rotation_xyzw, roll_deg, fov_y_deg, dof, focus, focus_distance_m, follow, ease}`（保留原始四元数与连续滚转角，无 ±45° 截断；亦支持 `look_at_m` 或 `forward` 配合 `roll_deg` 新建姿态）。最小合法关键帧间隔为 **9 ms**（`<= 8 ms` 即 `SameKeyframeMs` 视为同帧冲突报 `400 INVALID_KEY`）。区间为左闭右开 `[start_ms, end_ms)`（如需覆盖或删除恰好在演出终点 `Clock.EndMs` 的关键帧，可传 `end_ms = duration_ms + 1`）。
  - 虚化和对焦：`dof`（0–100，默认 0 不虚化）、`focus`（同 camera，默认 0 自动）、`focus_distance_m`（米，0.5–50；只给它就转为手动对焦）。**没给 `dof` 就按 0 写入**，修改原有镜头时请保留 `list` 返回的这三项；会丢掉原有虚化时，`warnings` 里有提示。区间外的虚化或对焦变化也计入 `outside_pose_changes`。
  - `dry_run:true`（默认）不写盘、不改内存，返回 `applied:false`、`version_token`、`revision`、`removed_keys`、`inserted_keys`、`outside_changed`、`outside_pose_changes`、`first_changed_ms`、`conflicts`、`can_apply`（受影响外邻段按全局 60 Hz 仿真网格及段内四分点检测）。
  - `dry_run:false` 必须提供 `expected_version_token`（防跨实例 ABA 写入；可额外附带 `expected_revision` 做双重校验）；若工作文件损坏或包含不受支持的格式/版本报 `409 WORKFILE_CORRUPTED`，若影响区间外相邻镜头切线且未显式传 `allow_outside_changes:true` 报 `409 OUTSIDE_RANGE_CHANGED`；若传 `backup_name` 先做非覆盖备份（重名报 `409 BACKUP_EXISTS`）；再写盘工作文件（支持 `File.Replace` 的桌面平台原子替换，失败报 `500 SAVE_FAILED`，内存零变更）；成功后产生恰好 1 步撤销并递增 `revision` / `version_token`。
- `set {keyframes:[…]}`：旧版整套替换，作为一步可以撤销。
  - 每项需要 `time`、`position`，以及 `look_at` 或 `forward`。
  - 可选字段：`fov`（默认 50）、`roll`（默认 0，旧接口限制 ±45°）、`dof`（默认 0）、`focus`（默认 0）、`focus_distance`、`follow`（默认 0）、`ease`（默认 smooth）。
  - 旧版秒级接口建议两个关键帧至少间隔 0.01 秒（引擎精确判重阈值 `SameKeyframeMs = 8 ms`，即 ≥ 9 ms 合法）。
- `add {time?, position?, look_at?/forward?, fov?, roll?, dof?, focus?, focus_distance?, follow?, ease?}`：添加一个关键帧。没给的机位参数取当前机位。
- `update {index, …}`：修改第 index 个（从 1 开始）。给 time 就把它移到这一秒（先校验全部参数与时间冲突，失败时不改坏原关键帧）。
- `delete {index}`、`clear`、`undo`、`redo`。
- 命名方案（用户可以在界面里切换）：
  - `save_scheme {name}`：把当前整套另存。
  - `load_scheme {name}`：载入，替换当前整套，可以撤销。
  - `list_schemes`
  - `delete_scheme {name}`
- 旧版编辑 action 可以加 `use_keyframes`，同时打开或关闭关键帧机位。

### screenshot `{time?, width?=960, ui?=false}`
- 给了 time 会先暂停并跳到这一秒。width 范围 320–1920。ui=true 截整个屏幕（包括界面），只在有桌面时有效。
- `image` 是 JPG 图片地址。`result` 为 `{time, size, chapter, camera, characters:[…]}`。
- characters 里每项是 `{n, id, name, head_world, hip_world, head_px, distance, face_dir, facing, facing_dot}`。
- 每次约 0.3–1 秒。只需要位置时用 `export_poses` 或 `characters`。

### characters `{time? | times? | start?,end?,step?=0.5, width?=960}`
- 不截图。取各个时刻的角色信息（字段同 screenshot），以及当时的机位 `camera {position,forward,fov}`。
- 返回 `{count, size, samples:[{time, chapter, camera, characters:[…]}]}`。
- 不给任何时间参数就取当前时刻。调用结束后播放头回到原来的位置。

### export_poses `{action?="start"|"status"|"cancel", start_ms, end_ms, rate_hz?=15, slots?, include_stage_events?=true, audio_cache_id?, output_dir?}`
- 无渲染固定步进导出角色 19 点最终世界坐标（`head`、`chest`、`hip`、水平虚拟估算眼 `eye_l`/`eye_r`、双肩/肘/腕/食指端/膝/踝/脚尖）、解剖朝向（`face_forward`、`chest_forward`、`body_up`）、眨眼/口型活动（`eye_l_open`、`eye_r_open`、`mouth_activity`），以及可选舞台/章节/BPM 事件（`events.jsonl`）。
- 与 `record` 互斥，立刻返回 `{state, export_id, path, stage_events_path, manifest_path, total_frames, ...}`，用 `{"action":"status"}` 查询进度和耗时，用 `{"action":"cancel"}` 取消；用户也可以在窗口里停止，`state` 同样是 `cancelled`，已导出的部分保留。结束或取消后自动恢复原播放头、暂停态、倍速、相机开关与手动构图。
- 固定采样率 `rate_hz` 支持 `4、12、15、30、60`，严格按左闭右开 `[start_ms, end_ms)` 网格采样（如 1000 ms @ 30 Hz 精确输出 30 帧），每帧同时记录整数 `requested_ms`（严格 `< end_ms`）、3 位小数 `exact_ms` 和 `actual_ms`。
- `eye_l`/`eye_r` 由解剖朝向推算，缺失骨骼填 `null`（绝不补零）。普通 VL 静默步进期间如需 MC 口型，可传已保存的 `audio_cache_id`。`poses.jsonl` 末尾 `footer` 会如实标注 `beats_available`（`events.jsonl` 仅包含舞台事件记录）。

### contact_sheet `{times_ms:[…], cameras:[…], tile_width?=480, aspect?=16/9, size_px?, format?="jpg", jpeg_quality?=90, settle_frames?=3, quality?, output_dir?}`
- 同帧多机位干净原图拼图（与 `record`、`export_poses` 互斥）：`times_ms`（1–8 个相对演出起点毫秒时刻）为行，`cameras`（1–8 个临时机位）为列；同一行冻结在同一仿真帧渲染所有机位，保留真实舞台大屏、粒子、追光与观众，不绘制任何叠加框。
- 每个机位可带可选 `id`/`label`，并在三种写法中选一种：`position_m`+`rotation_xyzw`（无损）、`position_m`+`look_at_m`，或内联无损 `keyframes`（支持 `fov_y_deg`/`roll_deg`、`follow` 与 `dof`/`focus`/`focus_distance_m`，不给就不虚化）。
- 返回并写出 `contact_sheet.jpg|png` 与 `sheet_meta.json`（含 `render_mode:"seek_still"`、总尺寸、单格尺寸及每格 `rect_px` 和精确相机位姿），供外部工具按需叠加 2D 骨骼/边距；结束后完整恢复原自由相机、跟踪态、播放头与关键帧状态。
- `contact_sheet` 为跳转定帧渲染（`seek_still`），用于权威核验机位角度、构图与安全边距；动态追光、粒子或渐变曝光效果请以连续 `record` 为准。

### record `{action?="start", start, end, format?="mp4", height?=1080, fps?=60, audio?=true, save_audio_cache?=false, audio_cache_id?, use_keyframes?=false, keyframes?, frame_origin_ms?, quality?, output_dir?, panorama?="none", ipd?=6.4}`
- 立刻返回 `{started, format, frames, fps, output_size, render_size, quality, audio, output_dir, panorama, renders_per_frame, requested_range_ms, effective_cache_range_ms?, audio_reused?, temp_keyframes?, frame_range?, completed?, last_output?, audio_cache_id?}`。异步任务用 `status.recorder` 看进度和结果。
- `format` 可选 `mp4`、`jpg`、`png`、`wav`。`height` 可选 `360、540、720、1080、1440、2160、2880、4320`；`fps` 可选 `12、15、30、60`（`360/540` 与 `12/15` 用于快速有声预览，不修改用户界面里的录制偏好）。
- **音频/口型缓存复用**：
  - `format:"wav"`（或 `save_audio_cache:true`）会在第 1 步录音后保存可复用的 `audio_cache_id`（默认在缓存尾部自动补录 100 ms 余量，受演出终点夹紧；`save_audio_cache:true` 与 `audio_cache_id` 互斥；`format:"wav"` 交付到 `output_dir` 的 WAV 文件仍精确按请求区间切片）。响应与 `status.recorder` 返回 `requested_range_ms` 与 `effective_cache_range_ms`。
  - 后续渲染同一演出来源和空间声模式下的任意子区间时传 `audio_cache_id`，跳过实时录音并按样本精确切片（若范围超出 `effective_cache_range_ms` 或模式不匹配，在启动前直接返回 `409 AUDIO_CACHE_MISMATCH` 且不暂停播放）。
  - 缓存最多保留最近 16 份，合计不超过 4 GB，超出时先删除较早的；被删除后再引用会返回 `404 AUDIO_CACHE_NOT_FOUND`。
- **临时无损路径与帧对齐**：
  - 传 `keyframes`（无损关键帧数组）仅用于本次渲染，不修改用户的活动路径、撤销栈或磁盘文件，结束后恢复原自由相机与跟踪状态。
  - 传 `frame_origin_ms`（相对演出起点的整数毫秒原点）时，局部预览按全局帧网格对齐，切点与整曲录制落在同一帧号；响应返回 `frame_range`，`status.recorder` 中另返回 `first_live_us`/`last_live_us`。
- **use_keyframes 默认是 false，会用当前机位录。** 要按用户运镜录，必须传 `use_keyframes:true`（传临时 `keyframes` 时会自动启用临时路径）。
- audio=true 且未复用缓存时会先实时播放一遍这一段来录声音和 MC 口型，然后才逐帧渲染。这需要电脑有可用的音频输出；失败时改用 audio=false。
- quality 是只用于这一次的画质，字段同 quality 工具，比如 `{"preset":"best"}`。
- output_dir 是只用于这一次的输出文件夹，要写完整路径。
- panorama 录全景：`360`（单眼 2:1）、`180`（单眼 1:1）、`vr180`（左右眼并排 2:1）、`360_3d`（左眼在上 1:1）。以机位为中心、朝机位的水平方向，画面保持水平；暗角、镜头光晕这类屏幕效果不录。height 取 1920、2880、3840（360_3d 取 3840、5760）。ipd 是 3D 的两眼距离（厘米）。mp4 会写入全景信息，文件名带 `_360`、`_180`、`_LR_180`、`_TB_360`。每帧要渲染 5–62 次，比普通录制慢得多。
- `{"action":"cancel"}`：停止录制。已渲染的部分会保留，除非编码器 10 秒内收不完尾。
- 速度参考：jpg 720p 每秒约 40 帧以上；360p/12fps 复用缓存预览可快于实时数倍；mp4 4K 每秒几帧；8K 每帧约 0.5 秒（用显卡编码时）。

### quality `{target?="preview"|"record", preset?, …}`
- 查看或修改观看画质（preview）或录制画质（record）。不给其他参数就只返回当前设置。
- preset 可选 original、high、best、extreme。
- 其余字段：super_sample、smaa、aniso、lod_bias、bloom、dither、monitor、codec（h264、h265、h265_gpu）、crf、ten_bit、chroma444、encoder_preset、png16、encoder_args。
- codec 的 h265_gpu 用显卡（NVIDIA）或 Mac 自带的编码芯片；Mac 上不支持 chroma444，encoder_preset 不起作用。
- encoder_args（仅 record）：附加编码参数，ffmpeg 写法，例如 `"-maxrate 40M -bufsize 80M"` 或 `"-x265-params aq-mode=3:psy-rd=2.0"`。接在其他设置之后，同一项以它为准；空字符串清除。只接受调整编码器的选项，不能改输入、输出和滤镜。
- 显卡内存不够时会自动降档，status 的 quality.active 显示实际用的设置。

### vr `{mode?="off"|"preview"|"steamvr"|"headset", scale?=0|1|2|3, smooth_turn?, wait?, action?, move?, look?, snapshot?=false, width?=1280}`（仅 Windows 和 Quest）
- 用 VR 看演出：按真人大小站在观看位置上。`preview` 在窗口里左右眼并排（鼠标拖动转头），`steamvr` 送到头显（要先开好 SteamVR）。开 steamvr 后可以带 `wait`（秒）等它启动好。在 Quest 上只有 `headset`，进演出就自动开。
- `action`：`next_spot`/`prev_spot` 换观看位置（开始的位置、正面、近景、台上、左侧、右侧、高远），`recenter` 回到当前位置的起点，`turn_left`/`turn_right` 转身 30°。`move` 沿视线水平走 [右, 上, 前]（米），`look` [转身度数, 低头度数]（低头只用于预览）。
- 返回 `{mode, rendering, status, eye_size, fps, refresh_hz, headset_tracked, hands, submitted, submit_error, spot, head, head_yaw, head_pitch}`；`snapshot:true` 另附窗口里的左右眼画面。开始录制会自动关掉 VR。

### practice `{mirror?, loop_start?, loop_end?, loop?, clear_loop?, gap?, bookmark?, index?, time?, label?, member?, solo?, cast?, stickers?, effects?, blur?, map?, map_size?, map_side?, map_camera?, window?, window_member?, window_framing?, window_size?, window_facing?, window_alone?}`
学舞蹈用的练习功能，与界面的「练习」「画面」抽屉同步。不给参数只返回状态（字段同 status 的 practice，另加 time、paused）。
- `mirror`：屏幕画面左右镜像；VR 里是整个场景左右对调，转头和走动仍照常。截图（ui=false）和录像不镜像；ui=true 截的是屏幕，是镜像的。
- 区间循环：`loop_start`、`loop_end`（秒），两个都给就打开循环；`loop` 开关（打开时不在区间里会跳到起点）；`clear_loop:true` 清除。放到终点时回到起点。`gap`（0–3 秒）：回到起点后先暂停倒数这么久再接着放，倒数时 `counting_down` 为 true。录制时不循环。
- 书签：`bookmark` 为 add（`time` 默认当前时间，可带 `label`）、rename（`index`、`label`）、delete（`index`）、go（`index`，跳过去）、loop（`index`：从这个书签到下一个设为循环并跳到开头）、clear。
- `member`（从 1 开始）加 `solo:true`：只显示这个成员，其他人不画出来（截图、录像和舞台大屏里也是）。跟拍用 camera 的 track。
- `cast`：显示哪些角色。`"all"` 全部，`"none"` 都不显示（只剩舞台），或成员序号的数组，例如 `[1,3]`。手里的道具和 cut-in 里的同一角色一起处理，截图、录像和舞台大屏里也是；只对这一次播放有效。`solo:true` 等于只有 `member` 一人的数组。
- `stickers`：叠在镜头上的贴纸（`has_stickers` 为 false 时这场演出没有，开关不起作用）。
- `effects`：粒子和光斑特效。
- `blur`：景深、柔焦、动感/放射模糊和画面扭曲（内容自带的画面后期）。status 的 `blur_now` 列出内容此刻打开的种类（depth_of_field、soft_focus、motion_blur、distortion，不管开关），`blur_removed` 为 true 表示正被去掉。
- `map`：走位图（屏幕上的俯视小图，录像里没有）。`map_size` 为 small、medium、large；`map_side` 为 auto、top、bottom，表示观众在图的哪边（auto：镜像时在上，否则在下）；`map_camera` 画出相机和它拍到的范围（默认开）。打开时状态里的 `map` 有：
  - `centre`：地图中心。`[0,0]` 是主舞台；不是时画面在另一处布景，下面的位置都从那里算起。单位是米，x 向观众的右边，y 远离观众。
  - `members [{n,on_stage,x,y,in_picture,facing}]`：`on_stage` 为 false 表示此刻不在这处布景或没有显示；`in_picture` 表示在画面里；`facing` 为 0 时身体正对观众，90 朝观众的右边。
  - `camera {shown,x,y,height,facing,down,fov}`：`facing` 同上，`down` 是向下看的度数。
- `window`：小窗（屏幕上另开一个画面，单独跟拍一名角色；截图、截屏和录像里没有，screenshot 的 `ui:true` 截的是屏幕，里面有）。`window_member` 为第几个角色，0 为自动（镜头正在看向或跟拍的角色，没有就是 1 号），只对这一次播放有效；`window_framing` 为 face、half、full；`window_size` 为 small、medium、large；`window_facing` 让机位随角色转身，始终在正面（默认关，固定在观众一侧）；`window_alone` 在小窗里不显示其他角色（默认开，主画面不受影响）。状态里的 `window` 有 `filming`（实际在拍第几个）和 `now`：live 正常，away 角色未登场，hidden 角色被 `cast` 隐藏，none 没有显示（关闭、录制中或正在编辑时间轴）。
- `hidden_renderers`：此刻被隐藏的渲染器个数，用来确认隐藏生效。
- 镜像、停顿秒数、贴纸和特效开关、走位图和小窗的设置是全局设置，下次打开还在；循环区间和书签按演出保存，再打开时区间还在但不自动循环。

## 5. 镜头关键帧的确切行为

- **作用范围**：一场演出只有一份关键帧，和界面上看到的是同一份，每次修改都会自动保存。时间用整场的时间轴。
- **最小间隔**：引擎同帧判重阈值 `SameKeyframeMs = 8 ms`，毫秒接口合法最小间隔为 **9 ms**（≤ 8 ms 拒收）；旧秒级接口建议 ≥ 0.01 秒。
- **只想改一首歌**：优先用 `keyframes` 的 `patch_range`（先 `dry_run:true` 检查 `outside_pose_changes`，再 `dry_run:false` 带 `expected_version_token` 与 `backup_name` 原子落盘）；若手动在整场首尾包边，前后各放一个 `cut` 或普通机位帧隔离平滑切线，其他章节就不受影响。
- **首尾**：第一个关键帧之前，镜头保持第一个关键帧的机位；最后一个之后，保持最后一个的机位。
- **ease**：每个关键帧的 ease 决定镜头从上一个关键帧怎么走到这一个。
  - `smooth`：三次 Hermite 曲线，切线由前后的关键帧决定（按时间间隔加权的 Catmull-Rom），速度连续。和 linear 段相接时延续那一段的速度；和 ease 段相接时，交界处速度为 0；在 cut 之后或第一个关键帧处，按到下一帧的直线速度起步。
  - `linear`：匀速直线。
  - `ease`：smoothstep，两端速度为 0，也就是缓入缓出。
  - `cut`：镜头停在上一个关键帧的机位，到这个关键帧的时刻直接跳过来。用它来分镜头。
- **插值方式**：
  - 位置、朝向、fov、roll、dof 都用同一个插值权重。前后两帧 `focus` 不同时，焦点从前一个目标慢慢移到后一个。
  - 朝向按四元数插值，插值的是方向，不是 look_at 那个点。所以两个关键帧看向不同的目标时，中间不一定一直对着某个点。要一直对准一个在移动的人，就加密关键帧，或者用 follow。
  - look_at 只在写入时换算成朝向；无损接口保存与回读精确四元数 `rotation_xyzw` 和连续 `roll_deg`。
- **follow**：
  - 一段的跟随对象取这段开头那个关键帧的 follow。
  - 跟随时每一帧都把镜头对准该角色的头部，没有平滑，会带上头部的小晃动。位置照常插值。
  - 换跟随对象时，在关键帧处瞬间切换。
- **暂停时**：每次跳转后，按关键帧摆一次机位（`export_poses` 导出期间不会覆盖手动调好的离线机位）。

## 6. 构图参考

- 先从 `status {"include":["capture_context"]}` 读出 `stage.center_m` 与 `stage.toward_audience`（普通 VL 为 `[0,0,-1]`，反向舞台为 `[0,0,1]`），以下正面距离均沿 `toward_audience` 方向偏移：
  - 全体：距舞台中心约 10.5 米、高 3.0 米，看向舞台中心上方 2.2 米，`fov 50`（等价于 `front` 预设）。
  - 半身：离人物 3–4 米，look_at 取头部下方约 0.2 米，fov 30–40。
  - 特写：离人物 1.5–2.5 米，fov 15–25，机位在人物前方稍偏上。
  - 低机位仰拍：y 取 0.4–0.8，舞台前沿可能会挡住画面，要截图确认。
  - 高位俯拍：y 取 5–9，可以展示队形和地面图案。舞台正上方约 y≈7.5 处有强光，容易过曝。
- 先用 `export_poses` 或 `characters` 确认主体走位、朝向与安全边距，再用 `screenshot` 与低清预览短片确认遮挡和节奏，最后才正式录制。

## 7. 限制和已知问题

- **跳转与连续播放不一致**：跳转后（seek，或 screenshot / characters 带 time），转场白光、粒子、花瓣这类效果和连续播放时不一定一样。以连续播放、`export_poses`（固定步进）或 `record` 的结果为准。`export_poses` 与 `record` 开始前都会先做段内预跑。
- **音乐节拍可用性**：仅当演出 Timeline 存在 `BPMTrack` 时 `events.jsonl` 才包含 `bpm_segment`；无 `BPMTrack` 时 `beats_available` 会明确标为 `false`，请结合 `record {"format":"wav","save_audio_cache":true}` 录出的真实音轨判断节拍和人声。
- **实时录音起始相位**：第 1 步实时录音受 60 Hz 帧步进与音频驱动回调块粒度影响，不同次冷录之间可能存在约 1 帧（10–20 ms）的起始相位抖动；需要多版预览完全对齐时，请缓存一次 `audio_cache_id` 并全程复用。
- **截图保存数量**：只保留最近 64 张。
- **输出位置**：Windows 默认在「视频/SekaiVL」，macOS 默认在「影片/SekaiVL」，安卓的 MP4 在相册的 Movies/SekaiVL。
- **安卓后台**：程序切到后台时不会响应。

## 8. 工作守则

- 关键帧是用户的作品。修改前优先使用 `keyframes` 的 `patch_range`（先 `dry_run:true` 预演，再 `dry_run:false` 带不重名的 `backup_name` 原子写入）；若用旧版 `clear`、`set`、`load_scheme`，必须先用 `save_scheme` 备份。
- 多次预演对比优先用 `record` 的临时 `keyframes` + `audio_cache_id`，不要反复覆写用户活动关键帧。
- 长时间录制（几分钟以上）开始前，先告诉用户预计要多久。
- 录制的产物在用户电脑上，报告时给出 `status` 里的 `last_output` 路径即可。

## 9. MCP（可选）

同一套工具也以 MCP（Streamable HTTP）的形式提供：`POST {{BASE}}/mcp`，请求头和上面一样（或地址带 `?token={{TOKEN}}`）。MCP 里截图直接以图片内容返回，其余行为相同。
