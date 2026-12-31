# Conversion checklist (imports + qualified references)

Dependencies first; circular groups must be handled together. Same-package unqualified references are not yet analyzed.

## Group 1

- [x] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\base\AFPDocument.java`

## Group 2

- [x] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\base\IHasName.java`

## Group 3

- [x] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\base\IHasRepeatingGroups.java`

## Group 4

- [x] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\base\RepeatingGroupPool.java`

## Group 5

- [x] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\base\SfiPool.java`

## Group 6

- [x] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\base\StructuredFieldBaseDataPool.java`

## Group 7

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\base\annotations\AFPField.java`

## Group 8

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\base\StructuredFieldBaseRepeatingGroups.java`

## Group 9

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\base\annotations\AFPType.java`

## Group 10

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\enums\AFPBasicDataType.java`

## Group 11

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\enums\AFPColorSpace.java`

## Group 12

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\enums\AFPObjectType.java`

## Group 13

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\enums\AFPReferenceCoordinateSystem.java`

## Group 14

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\enums\AFPUnitBase.java`

## Group 15

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\enums\IMutualExclusiveGroupedFlag.java`

## Group 16

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\enums\MutualExclusiveGroupedFlagHandler.java`

## Group 17

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\enums\SFCategory.java`

## Group 18

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\enums\SFClass.java`

## Group 19

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\enums\SFFlag.java`

## Group 20

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\enums\SFType.java`

## Group 21

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\enums\SFTypeID.java`

## Group 22

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\base\StructuredFieldPool.java`

## Group 23

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\exceptions\AFPException.java`

## Group 24

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\exceptions\AFPValidationException.java`

## Group 25

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\goca\DrawingOrderPool.java`

## Group 26

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\lineData\RCD_XMD_RecordTypeElementType.java`

## Group 27

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\util\Constants.java`

## Group 28 — circular

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\base\StructuredField.java`
- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\base\StructuredFieldBaseData.java`
- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\base\StructuredFieldBaseNameAndTriplets.java`
- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\base\StructuredFieldIntroducer.java`
- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\bcoca\BBC_BeginBarCodeObject.java`
- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\bcoca\BDD_BarCodeDataDescriptor.java`
- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\bcoca\EBC_EndBarCodeObject.java`
- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\enums\AFPColorValue.java`
- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\enums\AFPOrientation.java`
- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\exceptions\AFPParserException.java`
- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\exceptions\IAFPDecodeableWriteable.java`
- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\foca\CPC_CodePageControl.java`
- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\foca\CPD_CodePageDescriptor.java`
- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\foca\FNC_FontControl.java`
- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\goca\GAD_DrawingOrder.java`
- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\ioca\IPD_Segment.java`
- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\ioca\IpdSegmentPool.java`
- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\BPG_BeginPage.java`
- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\EPG_EndPage.java`
- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\MCC_MediumCopyCount.java`
- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\MCF_MapCodedFont_Format1.java`
- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\parser\AFPParserConfiguration.java`
- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\parser\TripletParser.java`
- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\ptoca\controlSequence\ControlSequencePool.java`
- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\ptoca\controlSequence\PTOCAControlSequence.java`
- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\triplets\Triplet.java`
- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\triplets\TripletPool.java`
- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\util\UtilBinaryDecoding.java`
- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\util\UtilCharacterEncoding.java`

## Group 29

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\base\IHasTriplets.java`

## Group 30

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\base\IRepeatingGroup.java`

## Group 31

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\base\RepeatingGroupBase.java`

## Group 32

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\base\RepeatingGroupWithTriplets.java`

## Group 33

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\base\StructuredFieldBaseName.java`

## Group 34

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\base\StructuredFieldBaseTriplets.java`

## Group 35

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\base\Undefined.java`

## Group 36

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\bcoca\BDA_BarCodeData.java`

## Group 37

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\cmoca\CMRTag.java`

## Group 38

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\cmoca\CMR_ColorManagementResource.java`

## Group 39

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\enums\AFPBackgroundMix.java`

## Group 40

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\enums\AFPForegroundMix.java`

## Group 41

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\foca\BCF_BeginCodedFont.java`

## Group 42

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\foca\BCP_BeginCodePage.java`

## Group 43

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\foca\BFN_BeginFont.java`

## Group 44

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\foca\CFC_CodedFontControl.java`

## Group 45

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\foca\CFI_CodedFontIndex.java`

## Group 46

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\foca\CPI_CodePageIndex.java`

## Group 47

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\foca\ECF_EndCodedFont.java`

## Group 48

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\foca\ECP_EndCodePage.java`

## Group 49

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\foca\EFN_EndFont.java`

## Group 50

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\foca\FND_FontDescriptor.java`

## Group 51

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\foca\FNG_FontPatterns.java`

## Group 52

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\foca\FNI_FontIndex.java`

## Group 53

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\foca\FNM_FontPatternsMap.java`

## Group 54

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\foca\FNN_FontNameMap.java`

## Group 55

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\foca\FNN_RepeatingGroup.java`

## Group 56

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\foca\FNN_TSIdentifier.java`

## Group 57

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\foca\FNO_FontOrientation.java`

## Group 58

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\foca\FNP_FontPosition.java`

## Group 59

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\goca\BGR_BeginGraphicsObject.java`

## Group 60

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\goca\EGR_EndGraphicsObject.java`

## Group 61

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\goca\GDD_GraphicsDataDescriptor.java`

## Group 62

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\goca\GDD_Parameter.java`

## Group 63

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\ioca\IDD_SelfDefiningField.java`

## Group 64

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\ioca\IDD_ImageDataDescriptor.java`

## Group 65

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\ioca\IPD_ImagePictureData.java`

## Group 66

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\lineData\BDM_BeginDataMap.java`

## Group 67

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\lineData\BDX_BeginDataMapTransmitionSubcase.java`

## Group 68

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\lineData\BPM_BeginPageMap.java`

## Group 69

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\lineData\CCP_ConditionalProcessingControl.java`

## Group 70

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\lineData\DXD_DataMapTransmitionSubcaseDescriptor.java`

## Group 71

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\lineData\EDM_EndDataMap.java`

## Group 72

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\lineData\EDX_EndDataMapTransmitionSubcase.java`

## Group 73

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\lineData\EPM_EndPageMap.java`

## Group 74

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\lineData\FDS_FixedDataSize.java`

## Group 75

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\lineData\FDX_FixedDataText.java`

## Group 76

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\lineData\IDM_InvokeDataMap.java`

## Group 77

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\lineData\LNC_LineDescriptorCount.java`

## Group 78

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\lineData\LND_LineDescriptor.java`

## Group 79

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\lineData\RCD_RecordDescriptor.java`

## Group 80

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\lineData\XMD_XMLDescriptor.java`

## Group 81

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\moca\MetadataObject.java`

## Group 82

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\BAG_BeginActiveEnvironmentGroup.java`

## Group 83

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\BDG_BeginDocumentEnvironmentGroup.java`

## Group 84

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\BDI_BeginDocumentIndex.java`

## Group 85

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\BDT_BeginDocument.java`

## Group 86

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\BFG_BeginFormEnvironmentGroup.java`

## Group 87

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\BFM_BeginFormMap.java`

## Group 88

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\BII_BeginIMImageObject.java`

## Group 89

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\BIM_BeginImageObject.java`

## Group 90

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\BMM_BeginMediumMap.java`

## Group 91

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\BMO_BeginOverlay.java`

## Group 92

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\BNG_BeginNamedPageGroup.java`

## Group 93

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\BOC_BeginObjectContainer.java`

## Group 94

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\BOG_BeginObjectEnvironmentGroup.java`

## Group 95

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\BPF_BeginPrintFile.java`

## Group 96

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\BPS_BeginPageSegment.java`

## Group 97

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\BRG_BeginResourceGroup.java`

## Group 98

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\BRS_BeginResource.java`

## Group 99

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\BSG_BeginResourceEnvironmentGroup.java`

## Group 100

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\CDD_ContainerDataDescriptor.java`

## Group 101

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\CTC_ComposedTextControl.java`

## Group 102

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\EAG_EndActiveEnvironmentGroup.java`

## Group 103

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\EDG_EndDocumentEnvironmentGroup.java`

## Group 104

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\EDI_EndDocumentIndex.java`

## Group 105

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\EDT_EndDocument.java`

## Group 106

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\EFG_EndFormEnvironmentGroup.java`

## Group 107

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\EFM_EndFormMap.java`

## Group 108

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\EII_EndIMImageObject.java`

## Group 109

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\EIM_EndImageObject.java`

## Group 110

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\EMM_EndMediumMap.java`

## Group 111

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\EMO_EndOverlay.java`

## Group 112

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\ENG_EndNamedPageGroup.java`

## Group 113

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\EOC_EndObjectContainer.java`

## Group 114

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\EOG_EndObjectEnvironmentGroup.java`

## Group 115

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\EPF_EndPrintFile.java`

## Group 116

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\EPS_EndPageSegment.java`

## Group 117

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\ERG_EndResourceGroup.java`

## Group 118

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\ERS_EndResource.java`

## Group 119

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\ESG_EndResourceEnvironmentGroup.java`

## Group 120

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\FGD_FormEnvironmentGroupDescriptor.java`

## Group 121

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\ICP_IMImageCellPosition.java`

## Group 122

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\IEL_IndexElement.java`

## Group 123

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\IID_IMImageInputDescriptor.java`

## Group 124

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\IMM_InvokeMediumMap.java`

## Group 125

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\IOB_IncludeObject.java`

## Group 126

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\IOC_IMImageOutputControl.java`

## Group 127

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\IPG_IncludePage.java`

## Group 128

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\IPO_IncludePageOverlay.java`

## Group 129

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\IPS_IncludePageSegment.java`

## Group 130

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\IRD_IMImageRasterData.java`

## Group 131

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\LLE_LinkLogicalElement.java`

## Group 132

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\MBC_MapBarCodeObject.java`

## Group 133

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\MCD_MapContainerData.java`

## Group 134

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\MCF_MapCodedFont_Format2.java`

## Group 135

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\MDD_MediumDescriptor.java`

## Group 136

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\MDR_MapDataResource.java`

## Group 137

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\MFC_MediumFinishingControl.java`

## Group 138

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\MGO_MapGraphicsObject.java`

## Group 139

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\MIO_MapImageObject.java`

## Group 140

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\MMC_MediumModificationControl.java`

## Group 141

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\MMD_MapMediaDestination.java`

## Group 142

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\MMO_MapMediumOverlay.java`

## Group 143

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\MMT_MapMediaType.java`

## Group 144

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\MPG_MapPage.java`

## Group 145

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\MPO_MapPageOverlay.java`

## Group 146

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\MPS_MapPageSegment.java`

## Group 147

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\MPT_MapPresentationText.java`

## Group 148

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\MSU_MapSuppression.java`

## Group 149

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\NOP_NoOperation.java`

## Group 150

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\OBD_ObjectAreaDescriptor.java`

## Group 151

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\OBP_ObjectAreaPosition.java`

## Group 152

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\OCD_ObjectContainerData.java`

## Group 153

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\PEC_PresentationEnvironmentControl.java`

## Group 154

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\PFC_PresentationFidelityControl.java`

## Group 155

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\PGD_PageDescriptor.java`

## Group 156

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\PGP_PagePosition_Format1.java`

## Group 157

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\PGP_PagePosition_Format2.java`

## Group 158

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\PMC_PageModificationControl.java`

## Group 159

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\PPO_PreprocessPresentationObject.java`

## Group 160

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca\TLE_TagLogicalElement.java`

## Group 161

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca_L\BCA_BeginColorAttributeTable.java`

## Group 162

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca_L\CAT_ColorAttributeTable.java`

## Group 163

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca_L\ECA_EndColorAttributeTable.java`

## Group 164

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\modca_L\MCA_MapColorAttributeTable.java`

## Group 165

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\parser\AFPScanner.java`

## Group 166

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\parser\ParallelPageParser.java`

## Group 167

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\ptoca\BPT_BeginPresentationTextObject.java`

## Group 168

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\ptoca\EPT_EndPresentationTextObject.java`

## Group 169

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\ptoca\PTD_PresentationTextDataDescriptor_Format1.java`

## Group 170

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\ptoca\controlSequence\Undefined.java`

## Group 171

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\writer\AFPWriterHumanReadable.java`

## Group 172

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\writer\IAFPWriter.java`

## Group 173

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\util\MnemonicPerformanceMonitor.java`

## Group 174

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\goca\GAD_GraphicsData.java`

## Group 175

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\util\PTXPerformanceMonitor.java`

## Group 176

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\parser\PTOCAControlSequenceParser.java`

## Group 177

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\ptoca\PTD_PresentationTextDataDescriptor_Format2.java`

## Group 178

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\ptoca\PTX_PresentationTextData.java`

## Group 179 — circular

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\base\StructuredFieldErrornouslyBuilt.java`
- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\parser\AFPParser.java`

## Group 180

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\util\UtilFile.java`

## Group 181

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\util\UtilReflection.java`

## Group 182

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\xml\Afp2XmlWriter.java`

## Group 183

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\xml\AfpJacksonXmlWriter.java`

## Group 184

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\xml\AfpStreamingXmlWriter.java`

## Group 185

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\xml\JacksonXmlMapperProvider.java`

## Group 186

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\xml\MnemonicXMLStreamWriter.java`

## Group 187

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\xml\OrderedResultCollector.java`

## Group 188

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\afp\parser\ParallelAfpConverter.java`

## Group 189

- [ ] `D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz\cli\Afp2Xml.java`
