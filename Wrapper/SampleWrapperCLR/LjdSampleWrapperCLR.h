#ifndef LJD_MEASUREEX_CLR_H
#define LJD_MEASUREEX_CLR_H
#define ExportCFunc extern "C" __declspec(dllexport)

typedef void (*ImageExecuted)();

struct LjdMeasureExStatus
{
    bool IsEnable;
    int ExecuteCount;
    double ExecuteTimeCostMs;
    bool IsResultEnable;
    bool IsJudgeAllOK;
};

//初始化LJD检测设定,若有已初始化的设定，则释放原有设定后重新新建设定
ExportCFunc bool Ljd_CreateMeasureEx(wchar_t* projectName, wchar_t* ljdMeasureFolder,
     wchar_t* headIP, bool useLJS, unsigned short serverPort, bool compileAssembly, bool shownAsLongTimeTask,
    wchar_t* ljdAssemblyPath,ImageExecuted imageExecuteCallback);
//void Ljd_BindingMFCViewer(LjDevExt::LjdevExt2dView^ view2D,LjdSampleWrapper::Ljd3DViewEx^ viewer3D);
//断开与硬件的连接、停止TCP服务器，并删除LJD检测设定相关对象，释放对应资源
ExportCFunc void Ljd_DisposeMeasureEx();
//新建2D/3D视图控件，若对应控件已存在，则直接跳过
ExportCFunc bool Ljd_CreateViewerForQT(bool create2DView, bool create3DView);
//释放2D/3D视图控件，若对应控件不存在，则直接跳过
ExportCFunc void Ljd_DisposeViewer(bool dispose2DView, bool dispose3DView);
//获取最后一次执行的结果文本和判定文本//使用指定路径的图像文件执行检测，返回是否执行成功
ExportCFunc bool Ljd_ExecuteLocalImage(wchar_t*  heightImgPath, wchar_t*  grayImgPath,bool exportData,bool saveImage);
//获取最后一次执行的结果文本和判定文本//使用指定路径的图像文件执行检测，返回是否执行成功pro
ExportCFunc bool Ljd_ExecuteLocalImagePro(wchar_t* heightImgPath, wchar_t* grayImgPath, bool exportData, bool saveImage,int imgidx);
//获取最后一次执行的结果文本和判定文本
ExportCFunc bool Ljd_GetDisplayText(void*& textBuf);

//获取最后一次执行的结果文本和判定文本
ExportCFunc bool Ljd_GetDisplayFullText(void*& fulltextBuf);
//释放文本指针使用的非托管内存、与Ljd_GetDisplayText配套使用
ExportCFunc void Ljd_FreeHGlobal(void* textBuf);
//设置数据输出对象(TCP/CSV）
ExportCFunc void Ljd_SetDataExport();
//设置判定对象
ExportCFunc void Ljd_SetJudgement();
//修改工具参数（区域和参数）
ExportCFunc void Ljd_SetToolParameter();
//修改CSV输出路径、历史图像输出路径
ExportCFunc void Ljd_SetPath(wchar_t* csvFileFullPath,wchar_t* rawImageFolder,wchar_t* filteredImageFolder);
//显示开源许可证窗口
ExportCFunc void Ljd_ShowOpenSourceLicense();
//开始高速图像获取
ExportCFunc int Ljd_StartImageReceiving();
//发送软触发（开始批处理）
ExportCFunc int Ljd_StartMeasure();
//停止高速图像获取
ExportCFunc int Ljd_StopImageReceiving();
//发送停止批处理信号（仅LJ-X)
ExportCFunc int Ljd_StopMeasure();
//获取3D视图控件句柄
ExportCFunc void* Ljd_Get3DViewHandle();
//获取3D视图控件句柄
ExportCFunc void* Ljd_Get2DViewHandle();
//使用最后一次检测结果更新3D控件
ExportCFunc void Ljd_Set3DView(bool fitColorRange);
//使用最后一次检测结果更新2D控件
ExportCFunc void Ljd_Set2DView(bool fitColorRange);
//使用LJDMeasureEx的状态
ExportCFunc bool Ljd_GetMeasureExStatus(LjdMeasureExStatus& status);
#endif // !LJD_MEASUREEX_CLR_H
