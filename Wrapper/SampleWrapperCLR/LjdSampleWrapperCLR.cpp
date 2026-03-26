#include "pch.h"

#include <iostream>
#include <string>
#include "LjdSampleWrapperCLR.h"

using namespace System;
using namespace System::Windows;
using namespace System::Windows::Forms;
using namespace System::Collections::Generic;
using namespace Runtime::InteropServices;
using namespace Keyence::LjDevCommon;
using namespace Keyence::LjDevMeasure;
using namespace LjDevExt;
using namespace LjdSampleWrapper;

ref class LjdMeasureExClr
{
public:
	static LjdMeasureEx^ measureEx = nullptr;
	static Ljd3DViewEx^ view3D = nullptr;
	static LjdevExt2dView^ view2D = nullptr;
	static Form^ form2D = nullptr;
	static Form^ form3D = nullptr;
};

//执行完成回调函数
ImageExecuted ExecutedCallback = NULL;



System::String^ ToCSString(wchar_t* text)
{
	if (text == NULL)
	{
		return "";
	}
	return Marshal::PtrToStringUni(*gcnew IntPtr(text));
}

void MeasureExImageExecuted(LjdMeasureEx^ sender)
{

	if (ExecutedCallback != NULL)
	{
		ExecutedCallback();
	}
}

bool IsMeasureExEnable()
{
	return LjdMeasureExClr::measureEx != nullptr && LjdMeasureExClr::measureEx->IsEnable;
}
bool IsView2DEnable()
{
	return LjdMeasureExClr::form2D != nullptr && LjdMeasureExClr::form2D->IsHandleCreated;
}
bool IsView3DEnable()
{
	return LjdMeasureExClr::form3D != nullptr && LjdMeasureExClr::form3D->IsHandleCreated;
}

bool Ljd_CreateMeasureEx(wchar_t* projectName, wchar_t* ljdMeasureFolder
, wchar_t* headIP, bool useLJS, unsigned short serverPort, bool compileAssembly, bool shownAsLongTimeTask,
	wchar_t* ljdAssemblyPath, ImageExecuted imageExecuteCallback)
{
	if (LjdMeasureExClr::measureEx != nullptr)
	{
		Ljd_DisposeMeasureEx();
	}
	LjdMeasureExClr::measureEx = gcnew LjdMeasureEx(ToCSString(projectName), ToCSString(ljdMeasureFolder),
		 ToCSString(headIP), useLJS, serverPort, compileAssembly, shownAsLongTimeTask, ToCSString(ljdAssemblyPath));
	bool result = IsMeasureExEnable();
	if (result)
	{
		LjdMeasureExClr::measureEx->ImageExecuted += gcnew LjdSampleWrapper::ImageExecutedEventHandler(MeasureExImageExecuted);
		ExecutedCallback = imageExecuteCallback;
	}
	return result;
}

void Ljd_DisposeMeasureEx()
{
	if (LjdMeasureExClr::measureEx != nullptr)
	{
		LjdMeasureEx::TryDispose(LjdMeasureExClr::measureEx);
	}
	delete LjdMeasureExClr::measureEx;
	LjdMeasureExClr::measureEx = nullptr;
}

bool Ljd_CreateViewerForQT(bool create2DView, bool create3DView)
{
	bool result = false;
	if (create2DView)
	{
		if (LjdMeasureExClr::view2D == nullptr)
		{
			LjdMeasureExClr::view2D = gcnew LjdevExt2dView();
		}
		if (LjdMeasureExClr::form2D == nullptr)
		{
			LjdMeasureExClr::form2D = gcnew Form();
			LjdMeasureExClr::form2D->Width = 40;
			LjdMeasureExClr::form2D->Height = 40;
		}
		LjdMeasureExClr::view2D->Dock = DockStyle::Fill;
		LjdMeasureExClr::form2D->Controls->Add(LjdMeasureExClr::view2D);
		LjdMeasureExClr::form2D->CreateControl();
		LjdMeasureExClr::form2D->Show();
		while (!LjdMeasureExClr::form2D->IsHandleCreated)
		{
			System::Windows::Forms::Application::DoEvents();
		}
		result = result || LjdMeasureExClr::view2D != nullptr;
	}
	if (create3DView)
	{
		if (LjdMeasureExClr::view3D == nullptr)
		{
			LjdMeasureExClr::view3D = gcnew Ljd3DViewEx();
		}
		if (LjdMeasureExClr::form3D == nullptr)
		{
			LjdMeasureExClr::form3D = gcnew Form();
			LjdMeasureExClr::form3D->Width = 40;
			LjdMeasureExClr::form3D->Height = 40;
		}
		LjdMeasureExClr::view3D->Dock = DockStyle::Fill;
		LjdMeasureExClr::form3D->Controls->Add(LjdMeasureExClr::view3D);
		LjdMeasureExClr::form3D->CreateControl();
		LjdMeasureExClr::form3D->Show();
		while (!LjdMeasureExClr::form3D->IsHandleCreated)
		{
			System::Windows::Forms::Application::DoEvents();
		}
		result = result || LjdMeasureExClr::view3D != nullptr;
	}
	return result;
}

void Ljd_BindingMFCViewer(LjDevExt::LjdevExt2dView^ view2D, LjdSampleWrapper::Ljd3DViewEx^ viewer3D)
{
	if (view2D != nullptr && LjdMeasureExClr::view2D == nullptr)
	{
		LjdMeasureExClr::view2D = view2D;
	}
	if (viewer3D != nullptr && LjdMeasureExClr::view3D == nullptr)
	{
		LjdMeasureExClr::view3D = viewer3D;
	}
}

void Ljd_DisposeViewer(bool dispose2DView, bool dispose3DView)
{
	if (dispose2DView)
	{
		if (LjdMeasureExClr::form2D != nullptr)
		{
			LjdMeasureExClr::form2D->Close();
			delete LjdMeasureExClr::form2D;
		}
		if (LjdMeasureExClr::view2D != nullptr)
		{
			delete LjdMeasureExClr::view2D;
		}
		LjdMeasureExClr::form2D = nullptr;
		LjdMeasureExClr::view2D = nullptr;
	}
	if (dispose3DView)
	{
		if (LjdMeasureExClr::form3D != nullptr)
		{
			LjdMeasureExClr::form3D->Close();
			delete LjdMeasureExClr::form3D;
		}
		if (LjdMeasureExClr::view3D != nullptr)
		{
			delete LjdMeasureExClr::view3D;
		}
		LjdMeasureExClr::view3D = nullptr;
		LjdMeasureExClr::form3D = nullptr;
	}
}

bool Ljd_ExecuteLocalImage(wchar_t* heightImgPath, wchar_t* grayImgPath, bool exportData, bool saveImage)
{
	if (!IsMeasureExEnable()) { return false; }
	LHeightImage^ heightImg = gcnew LHeightImage();
	LGrayImage^ grayImg = gcnew LGrayImage();
	LImageFileIO::Read(*heightImg, ToCSString(heightImgPath));
	LImageFileIO::Read(*grayImg, ToCSString(grayImgPath));
	return LjdMeasureExClr::measureEx->Execute(*heightImg, *grayImg, exportData, saveImage);
}

bool Ljd_ExecuteLocalImagePro(wchar_t* heightImgPath, wchar_t* grayImgPath, bool exportData, bool saveImage,int imageidx)
{
	if (!IsMeasureExEnable()) { return false; }
	// 检查测量模块有效性

	bool isImgExist = true;
	int imgIdx = imageidx;

	if (LjdMeasureExClr::measureEx->MeasureType == LMeasureTypeEx::Normal) {
		// 普通测量模式
		LHeightImage^ heightImg = gcnew LHeightImage();
		LGrayImage^ grayImg = gcnew LGrayImage();

		// 构建文件路径
		String^ heightPath = System::IO::Path::Combine(
			ToCSString(heightImgPath),
			String::Format("height_{0}.png", imgIdx)
		);
		

		// 读取图像文件
		LImageFileIO::Read(*heightImg, heightPath);
		LImageFileIO::Read(*grayImg, heightPath->Replace("height", "gray"));


		// 验证图像有效性
		isImgExist = isImgExist = (heightImg->YSize > 10) && (heightImg->XSize == 3200);
		
		
		
		bool a =LjdMeasureExClr::measureEx->Execute(*heightImg, *grayImg, exportData, saveImage);

		//}
	}
	else {
		// 组合测量模式
		
		int combineCount = LjdMeasureExClr::measureEx->CombineImageCount;
		array<Keyence::LjDevCommon::LHeightImage,1>  ^heightImgs = gcnew array<Keyence::LjDevCommon::LHeightImage, 1>(combineCount);
		array<Keyence::LjDevCommon::LGrayImage, 1>  ^grayImgs = gcnew array<Keyence::LjDevCommon::LGrayImage, 1>(combineCount);

		for (int i = 0; i < combineCount && isImgExist; i++) {
			// 生成子目录路径（A、B、C...）
			String^ subDir = Char::ToString((wchar_t)('A' + i));
			String^ heightPath = System::IO::Path::Combine(
				ToCSString(heightImgPath),subDir,
				String::Format("height_{0}.png", imgIdx)
			);

			// 初始化图像对象
			//heightImgs[i] = gcnew Keyence::LjDevCommon::LHeightImage();
			//grayImgs[i] = gcnew LGrayImage();

			// 读取图像文件
			LImageFileIO::Read(heightImgs[i],heightPath);
			LImageFileIO::Read(grayImgs[i], heightPath->Replace("height", "gray"));
			
			// 验证有效性
			isImgExist = isImgExist = (heightImgs[i].YSize> 10) && (heightImgs[i].XSize == 3200);
		}

		//if (isImgExist) {
			
			LjdMeasureExClr::measureEx->Execute(heightImgs, grayImgs, exportData, saveImage);
			
		//}
	}

	// 显示错误提示
	Console::WriteLine("isImgExist1:{0}", isImgExist.ToString());
	if (!isImgExist) {
		System::Windows::Forms::MessageBox::Show(
			
			"目标图像不存在或图像文件无效",
			"错误",
			MessageBoxButtons::OK,
			MessageBoxIcon::Warning
		);
	}
	

	// 显示错误提示
	Console::WriteLine("isImgExist2:{0}", isImgExist.ToString());
	if (!isImgExist) {
		System::Windows::Forms::MessageBox::Show("图像错误");
		
	}
}


bool Ljd_GetDisplayText(void*& textBuf)
{
	textBuf = NULL;
	if (!IsMeasureExEnable()) { return false; }
	array<String^>^ resultTexts;
	array<String^>^ judgeTexts;
	bool result = LjdMeasureExClr::measureEx->GetDisplayText(resultTexts, judgeTexts);
	
	if (result)
	{
		String^ dstString = String::Format("{1:S}\r\n{0:S}",
			resultTexts != nullptr && resultTexts->Length > 0 ? String::Join("", resultTexts) : "",
			judgeTexts != nullptr && judgeTexts->Length > 0 ? String::Join("\r\n", judgeTexts) : "");
		if (dstString != nullptr && dstString->Length > 0)
		{
			IntPtr strPtr = Marshal::StringToHGlobalUni(dstString);
			if (strPtr != IntPtr::Zero)
			{
				textBuf = strPtr.ToPointer();
			}
		}
	}
	return textBuf != NULL;
}

bool Ljd_GetDisplayFullText(void*& fulltextBuf)
{
	fulltextBuf = NULL;
	if (!IsMeasureExEnable()) { return false; }
	LjdExecuteResult^ result = LjdMeasureExClr::measureEx->ExecuteResult;
	List<Keyence::LjDevMeasure::ILToolInfo^>^ RES = result->Results;
	
	// 安全获取第6个结果（索引5）
	LProfilePositionToolInfo^ position = dynamic_cast<LProfilePositionToolInfo^>(RES[5]);
	if (position == nullptr) throw gcnew InvalidCastException("Invalid cast to LProfilePositionToolInfo");

	// 获取位置结果
	LProfilePositionResult^ center = dynamic_cast<LProfilePositionResult^>(position->Result);
	if (center == nullptr) throw gcnew InvalidCastException("Invalid cast to LProfilePositionResult");

	// 获取所有剖面位置结果
	array<LEachProfilePositionResult>^ fil = center->EachResults;

	// 构建结果字符串
	System::Text::StringBuilder^ sb = gcnew System::Text::StringBuilder();
	for (int i = 0; i < fil->Length; i++)
	{
		sb->AppendFormat("index:{0}X:{1} Z:{2}",
			i.ToString(),
			fil[i].ProfilePosition.AbsolutePosition.X,
			fil[i].ProfilePosition.AbsolutePosition.Z,
			fil[i].ProfilePosition.AbsolutePosition.Y);
			
	}
	String^ dstString1 = sb->ToString();



	//String^ dstString1 = RES->Count.ToString();
	//printf("1112334");
	//printf("%s",dstString1);
	//printf("4321");
	array<String^>^ resultTexts;
	array<String^>^ judgeTexts;
	bool result1 = LjdMeasureExClr::measureEx->GetDisplayText(resultTexts, judgeTexts);

	if (result1)
	{
	
		if (dstString1 != nullptr && dstString1->Length > 0)
		{
			IntPtr strPtr = Marshal::StringToHGlobalUni(dstString1);
			if (strPtr != IntPtr::Zero)
			{
				fulltextBuf = strPtr.ToPointer();
			}
		}
	}
	return fulltextBuf != NULL;
}

void Ljd_FreeHGlobal(void* textBuf)
{
	if (textBuf != NULL)
	{
		Marshal::FreeHGlobal(*gcnew System::IntPtr(textBuf));
	}
}

void Ljd_SetDataExport()
{
	if (!IsMeasureExEnable()) { return; }
	LjdMeasureExClr::measureEx->SetDataExport();
}

void Ljd_SetJudgement()
{
	if (!IsMeasureExEnable()) { return; }
	LjdMeasureExClr::measureEx->SetJudgement();
}

void Ljd_SetToolParameter()
{
	if (!IsMeasureExEnable()) { return; }
	LjdMeasureExClr::measureEx->SetToolParameter();
}

void Ljd_SetPath(wchar_t* csvFileFullPath, wchar_t* rawImageFolder, wchar_t* filteredImageFolder)
{
	if (!IsMeasureExEnable()) { return; }
	LjdMeasureExClr::measureEx->CsvFile = ToCSString(csvFileFullPath);
	LjdMeasureExClr::measureEx->RawImageFolder = ToCSString(rawImageFolder);
	LjdMeasureExClr::measureEx->FilteredImageFolder = ToCSString(filteredImageFolder);
}
void Ljd_ShowOpenSourceLicense()
{
	LjdMeasureEx::ShowOpenSourceLicense();
}

int Ljd_StartImageReceiving()
{
	if (!IsMeasureExEnable()) { return 4096; }
	return LjdMeasureExClr::measureEx->StartImageReceiving();
}

int Ljd_StartMeasure()
{
	if (!IsMeasureExEnable()) { return 4096; }
	return LjdMeasureExClr::measureEx->StartMeasure();
}
int Ljd_StopImageReceiving()
{
	if (!IsMeasureExEnable()) { return 4096; }
	return LjdMeasureExClr::measureEx->StopImageReceiving();
}
int Ljd_StopMeasure()
{
	if (!IsMeasureExEnable()) { return 4096; }
	return LjdMeasureExClr::measureEx->StopMeasure();
}

void* Ljd_Get3DViewHandle()
{
	return IsView3DEnable() ? LjdMeasureExClr::form3D->Handle.ToPointer() : NULL;
}
void* Ljd_Get2DViewHandle()
{
	return IsView2DEnable() ? LjdMeasureExClr::form2D->Handle.ToPointer() : NULL;
}

void Ljd_Set3DView(bool fitColorRange)
{
	Console::WriteLine("3DViewProblems0{0}", fitColorRange.ToString());
	try
	{
		Console::WriteLine("3DViewProblems1{0}", fitColorRange.ToString());
		if (!IsMeasureExEnable() || LjdMeasureExClr::view3D == nullptr)
		{
			Console::WriteLine("3DViewProblems2");
			return;
		}
		LjdExecuteResult^ result = LjdMeasureExClr::measureEx->ExecuteResult;
		if (result == nullptr || !result->IsEnable) {
			Console::WriteLine("3DViewProblems3");
			return; }
		if (result->DstHeightImages->Length > 0) {
			LjdMeasureExClr::view3D->SetImageEx(result->DstHeightImages, result->DstGrayImages);
		}
		else
		{
			LjdMeasureExClr::view3D->SetImageEx(result->DstHeightImage, result->DstGrayImage);
		}
		
		Console::WriteLine("3DViewProblems4");
		if (fitColorRange)
		{
			Console::WriteLine("3DViewProblems5");
			LjdMeasureExClr::view3D->LJView3D->ColorRangeFitCommand->Execute();
		}
		LjdMeasureExClr::view3D->LJView3D->SetToolInfo(result->Results);
	}
	catch(...)
	{

	}
}

void Ljd_Set2DView(bool fitColorRange)
{
	Console::WriteLine("Try To Set 2D View");
	try
	{
		if (!IsMeasureExEnable() || LjdMeasureExClr::view2D == nullptr)
		{
			return;
		}
		LjdExecuteResult^ result = LjdMeasureExClr::measureEx->ExecuteResult;
		if (result == nullptr || !result->IsEnable) 
		{
			Console::WriteLine("2DViewProblems:{0}");
			return; 
		}

		if (result->DstHeightImages->Length > 0) {
			LjdMeasureExClr::view2D->SetImage(result->DstHeightImages, result->DstGrayImages);
		}
		else
		{
			LjdMeasureExClr::view2D->SetImage(result->DstHeightImage, result->DstGrayImage);
		}



		
		if (fitColorRange)
		{
			LjdMeasureExClr::view2D->ColorRangeFitCommand();
		}
		LjdMeasureExClr::view2D->SetToolInfo(result->Results);
	}
	catch(...)
	{

	}
	if (!IsMeasureExEnable() || !IsView2DEnable())
	{
		return;
	}
}

bool Ljd_GetMeasureExStatus(LjdMeasureExStatus& status)
{
	status = LjdMeasureExStatus();
	if (!IsMeasureExEnable()) { return false; }
	status.ExecuteCount = LjdMeasureExClr::measureEx->ExecuteCount;
	status.ExecuteTimeCostMs = LjdMeasureExClr::measureEx->ExecuteTimeCost.TotalMilliseconds;
	status.IsEnable = true;
	status.IsJudgeAllOK = LjdMeasureExClr::measureEx->IsJudgeAllOK;
	status.IsResultEnable = LjdMeasureExClr::measureEx->ExecuteResult != nullptr && LjdMeasureExClr::measureEx->ExecuteResult->IsEnable;
	return true;
}