// Written by the generator of the intrinsics classes (see X86/*.cs of the core library).
using System;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;

public static class Avx512FTests
{
    public static void Run()
    {
        Check.Begin("Avx512F", Avx512F.IsSupported);
        if (Avx512F.IsSupported)
        {
            M824();
            M825();
            M826();
            M827();
            M828();
            M829();
            M830();
            M831();
            M832();
            M833();
            M834();
            M835();
            M836();
            M837();
            M838();
            M839();
            M840();
            M841();
            M842();
            M843();
            M844();
            M845();
            M846();
            M847();
            M848();
            M849();
            M850();
            M851();
            M852();
            M853();
            M854();
            M855();
            M856();
            M857();
            M858();
            M859();
            M860();
            M861();
            M862();
            M863();
            M864();
            M865();
            M866();
            M867();
            M868();
            M869();
            M870();
            M871();
            M872();
            M873();
            M874();
            M875();
            M876();
            M877();
            M878();
            M879();
            M880();
            M881();
            M882();
            M883();
            M884();
            M885();
            M886();
            M887();
            M888();
            M889();
            M890();
            M891();
            M892();
            M893();
            M894();
            M895();
            M896();
            M897();
            M898();
            M899();
            M900();
            M901();
            M902();
            M903();
            M904();
            M905();
            M906();
            M907();
            M908();
            M909();
            M910();
            M911();
            M912();
            M913();
            M914();
            M915();
            M916();
            M917();
            M918();
            M919();
            M920();
            M921();
            M922();
            M923();
            M924();
            M925();
            M926();
            M927();
            M928();
            M929();
            M930();
            M931();
            M932();
            M933();
            M934();
            M935();
            M936();
            M937();
            M938();
            M939();
            M940();
            M941();
            M942();
            M943();
            M944();
            M945();
            M946();
            M947();
            M948();
            M949();
            M950();
            M951();
            M952();
            M953();
            M954();
            M955();
            M956();
            M957();
            M958();
            M959();
            M960();
            M961();
            M962();
            M963();
            M964();
            M965();
            M966();
            M967();
            M968();
            M969();
            M970();
            M971();
            M972();
            M973();
            M974();
            M975();
            M976();
            M977();
            M978();
            M979();
            M980();
            M981();
            M982();
            M983();
            M984();
            M985();
            M986();
            M987();
            M988();
            M989();
            M990();
            M991();
            M992();
            M993();
            M994();
            M995();
            M996();
            M997();
            M998();
            M999();
            M1000();
            M1001();
            M1002();
            M1003();
            M1004();
            M1005();
            M1006();
            M1007();
            M1008();
            M1009();
            M1010();
            M1011();
            M1012();
            M1013();
            M1014();
            M1015();
            M1016();
            M1017();
            M1018();
            M1019();
            M1020();
            M1021();
            M1022();
            M1023();
            M1024();
            M1025();
            M1026();
            M1027();
            M1028();
            M1029();
            M1030();
            M1031();
            M1032();
            M1033();
            M1034();
            M1035();
            M1036();
            M1037();
            M1038();
            M1039();
            M1040();
            M1041();
            M1042();
            M1043();
            M1044();
            M1045();
            M1046();
            M1047();
            M1048();
            M1049();
            M1050();
            M1051();
            M1052();
            M1053();
            M1054();
            M1055();
            M1056();
            M1057();
            M1058();
            M1059();
            M1060();
            M1061();
            M1062();
            M1063();
            M1064();
            M1065();
            M1066();
            M1067();
            M1068();
            M1069();
            M1070();
            M1071();
            M1072();
            M1073();
            M1074();
            M1075();
            M1076();
            M1077();
            M1078();
            M1079();
            M1080();
            M1081();
            M1082();
            M1083();
            M1084();
            M1085();
            M1086();
            M1087();
            M1088();
            M1089();
            M1090();
            M1091();
            M1092();
            M1093();
            M1094();
            M1095();
            M1096();
            M1097();
            M1098();
            M1099();
            M1100();
            M1101();
            M1102();
            M1103();
            M1104();
            M1105();
            M1106();
            M1107();
            M1108();
            M1109();
            M1110();
            M1111();
            M1112();
            M1113();
            M1114();
            M1115();
            M1116();
            M1117();
            M1118();
            M1119();
            M1120();
            M1121();
            M1122();
            M1123();
            M1124();
            M1125();
            M1126();
            M1127();
            M1128();
            M1129();
            M1130();
            M1131();
            M1132();
            M1133();
            M1134();
            M1135();
            M1136();
            M1137();
            M1138();
            M1139();
            M1140();
            M1141();
            M1142();
            M1143();
            M1144();
            M1145();
            M1146();
            M1147();
            M1148();
            M1149();
            M1150();
            M1151();
            M1152();
            M1153();
            M1154();
            M1155();
            M1156();
            M1157();
            M1158();
            M1159();
            M1160();
            M1161();
            M1162();
            M1163();
            M1164();
            M1165();
            M1166();
            M1167();
            M1168();
            M1169();
            M1170();
            M1171();
            M1172();
            M1173();
            M1174();
            M1175();
            M1176();
            M1177();
            M1178();
            M1179();
            M1180();
            M1181();
            M1182();
            M1183();
            M1184();
            M1185();
            M1186();
            M1187();
            M1188();
            M1189();
            M1190();
            M1191();
            M1192();
            M1193();
            M1194();
            M1195();
            M1196();
            M1197();
            M1198();
            M1199();
            M1200();
            M1201();
            M1202();
            M1203();
            M1204();
            M1205();
            M1206();
            M1207();
            M1208();
            M1209();
            M1210();
            M1211();
            M1212();
            M1213();
            M1214();
            M1215();
            M1216();
            M1217();
            M1218();
            M1219();
            M1220();
            M1221();
            M1222();
            M1223();
            M1224();
            M1225();
            M1226();
            M1227();
            M1228();
            M1229();
            M1230();
            M1231();
            M1232();
            M1233();
            M1234();
            M1235();
            M1236();
            M1237();
            M1238();
            M1239();
            M1240();
            M1241();
            M1242();
            M1243();
            M1244();
            M1245();
            M1246();
            M1247();
            M1248();
            M1249();
            M1250();
            M1251();
            M1252();
            M1253();
            M1254();
            M1255();
            M1256();
            M1257();
            M1258();
            M1259();
            M1260();
            M1261();
            M1262();
            M1263();
            M1264();
            M1265();
            M1266();
            M1267();
            M1268();
            M1269();
            M1270();
            M1271();
            M1272();
            M1273();
            M1274();
            M1275();
            M1276();
            M1277();
            M1278();
            M1279();
            M1280();
            M1281();
            M1282();
            M1283();
            M1284();
            M1285();
            M1286();
            M1287();
            M1288();
            M1289();
            M1290();
            M1291();
            M1292();
            M1293();
            M1294();
        }
        Check.End(471);
        Check.Begin("Avx512F.VL", Avx512F.VL.IsSupported);
        if (Avx512F.VL.IsSupported)
        {
            M1295();
            M1296();
            M1297();
            M1298();
            M1299();
            M1300();
            M1301();
            M1302();
            M1303();
            M1304();
            M1305();
            M1306();
            M1307();
            M1308();
            M1309();
            M1310();
            M1311();
            M1312();
            M1313();
            M1314();
            M1315();
            M1316();
            M1317();
            M1318();
            M1319();
            M1320();
            M1321();
            M1322();
            M1323();
            M1324();
            M1325();
            M1326();
            M1327();
            M1328();
            M1329();
            M1330();
            M1331();
            M1332();
            M1333();
            M1334();
            M1335();
            M1336();
            M1337();
            M1338();
            M1339();
            M1340();
            M1341();
            M1342();
            M1343();
            M1344();
            M1345();
            M1346();
            M1347();
            M1348();
            M1349();
            M1350();
            M1351();
            M1352();
            M1353();
            M1354();
            M1355();
            M1356();
            M1357();
            M1358();
            M1359();
            M1360();
            M1361();
            M1362();
            M1363();
            M1364();
            M1365();
            M1366();
            M1367();
            M1368();
            M1369();
            M1370();
            M1371();
            M1372();
            M1373();
            M1374();
            M1375();
            M1376();
            M1377();
            M1378();
            M1379();
            M1380();
            M1381();
            M1382();
            M1383();
            M1384();
            M1385();
            M1386();
            M1387();
            M1388();
            M1389();
            M1390();
            M1391();
            M1392();
            M1393();
            M1394();
            M1395();
            M1396();
            M1397();
            M1398();
            M1399();
            M1400();
            M1401();
            M1402();
            M1403();
            M1404();
            M1405();
            M1406();
            M1407();
            M1408();
            M1409();
            M1410();
            M1411();
            M1412();
            M1413();
            M1414();
            M1415();
            M1416();
            M1417();
            M1418();
            M1419();
            M1420();
            M1421();
            M1422();
            M1423();
            M1424();
            M1425();
            M1426();
            M1427();
            M1428();
            M1429();
            M1430();
            M1431();
            M1432();
            M1433();
            M1434();
            M1435();
            M1436();
            M1437();
            M1438();
            M1439();
            M1440();
            M1441();
            M1442();
            M1443();
            M1444();
            M1445();
            M1446();
            M1447();
            M1448();
            M1449();
            M1450();
            M1451();
            M1452();
            M1453();
            M1454();
            M1455();
            M1456();
            M1457();
            M1458();
            M1459();
            M1460();
            M1461();
            M1462();
            M1463();
            M1464();
            M1465();
            M1466();
            M1467();
            M1468();
            M1469();
            M1470();
            M1471();
            M1472();
            M1473();
            M1474();
            M1475();
            M1476();
            M1477();
            M1478();
            M1479();
            M1480();
            M1481();
            M1482();
            M1483();
            M1484();
            M1485();
            M1486();
            M1487();
            M1488();
            M1489();
            M1490();
            M1491();
            M1492();
            M1493();
            M1494();
            M1495();
            M1496();
            M1497();
            M1498();
            M1499();
            M1500();
            M1501();
            M1502();
            M1503();
            M1504();
            M1505();
            M1506();
            M1507();
            M1508();
            M1509();
            M1510();
            M1511();
            M1512();
            M1513();
            M1514();
            M1515();
            M1516();
            M1517();
            M1518();
            M1519();
            M1520();
            M1521();
            M1522();
            M1523();
            M1524();
            M1525();
            M1526();
            M1527();
            M1528();
            M1529();
            M1530();
            M1531();
            M1532();
            M1533();
            M1534();
            M1535();
            M1536();
            M1537();
            M1538();
            M1539();
            M1540();
            M1541();
            M1542();
            M1543();
            M1544();
            M1545();
            M1546();
            M1547();
            M1548();
            M1549();
            M1550();
            M1551();
            M1552();
            M1553();
            M1554();
            M1555();
            M1556();
            M1557();
            M1558();
            M1559();
            M1560();
            M1561();
            M1562();
            M1563();
            M1564();
            M1565();
            M1566();
            M1567();
            M1568();
            M1569();
            M1570();
            M1571();
            M1572();
            M1573();
            M1574();
            M1575();
            M1576();
            M1577();
            M1578();
            M1579();
            M1580();
            M1581();
            M1582();
            M1583();
            M1584();
            M1585();
            M1586();
            M1587();
            M1588();
            M1589();
            M1590();
            M1591();
            M1592();
            M1593();
            M1594();
            M1595();
            M1596();
            M1597();
            M1598();
            M1599();
            M1600();
            M1601();
            M1602();
            M1603();
            M1604();
            M1605();
            M1606();
            M1607();
            M1608();
            M1609();
            M1610();
            M1611();
            M1612();
            M1613();
            M1614();
            M1615();
            M1616();
            M1617();
            M1618();
            M1619();
            M1620();
            M1621();
            M1622();
            M1623();
            M1624();
            M1625();
            M1626();
            M1627();
        }
        Check.End(333);
        Check.Begin("Avx512F.X64", Avx512F.X64.IsSupported);
        if (Avx512F.X64.IsSupported)
        {
            M1628();
            M1629();
            M1630();
            M1631();
            M1632();
            M1633();
            M1634();
            M1635();
            M1636();
            M1637();
            M1638();
            M1639();
            M1640();
            M1641();
        }
        Check.End(14);
    }

    private static void M824()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Add(In.V512f32(0), In.V512f32(7)));
        hash = Hash.Add(hash, Avx512F.Add(In.V512f32(11), In.V512f32(18)));
        Check.Result(824, "Avx512F.Add(Vector512<float>, Vector512<float>)", hash);
    }

    private static void M825()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Subtract(In.V512f32(0), In.V512f32(7)));
        hash = Hash.Add(hash, Avx512F.Subtract(In.V512f32(11), In.V512f32(18)));
        Check.Result(825, "Avx512F.Subtract(Vector512<float>, Vector512<float>)", hash);
    }

    private static void M826()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Multiply(In.V512f32(0), In.V512f32(7)));
        hash = Hash.Add(hash, Avx512F.Multiply(In.V512f32(11), In.V512f32(18)));
        Check.Result(826, "Avx512F.Multiply(Vector512<float>, Vector512<float>)", hash);
    }

    private static void M827()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Divide(In.V512f32(0), In.V512f32(7)));
        hash = Hash.Add(hash, Avx512F.Divide(In.V512f32(11), In.V512f32(18)));
        Check.Result(827, "Avx512F.Divide(Vector512<float>, Vector512<float>)", hash);
    }

    private static void M828()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Min(In.V512f32(0), In.V512f32(7)));
        hash = Hash.Add(hash, Avx512F.Min(In.V512f32(11), In.V512f32(18)));
        Check.Result(828, "Avx512F.Min(Vector512<float>, Vector512<float>)", hash);
    }

    private static void M829()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Max(In.V512f32(0), In.V512f32(7)));
        hash = Hash.Add(hash, Avx512F.Max(In.V512f32(11), In.V512f32(18)));
        Check.Result(829, "Avx512F.Max(Vector512<float>, Vector512<float>)", hash);
    }

    private static void M830()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.UnpackHigh(In.V512f32(0), In.V512f32(7)));
        hash = Hash.Add(hash, Avx512F.UnpackHigh(In.V512f32(11), In.V512f32(18)));
        Check.Result(830, "Avx512F.UnpackHigh(Vector512<float>, Vector512<float>)", hash);
    }

    private static void M831()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.UnpackLow(In.V512f32(0), In.V512f32(7)));
        hash = Hash.Add(hash, Avx512F.UnpackLow(In.V512f32(11), In.V512f32(18)));
        Check.Result(831, "Avx512F.UnpackLow(Vector512<float>, Vector512<float>)", hash);
    }

    private static void M832()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Scale(In.V512f32(0), In.V512f32(7)));
        hash = Hash.Add(hash, Avx512F.Scale(In.V512f32(11), In.V512f32(18)));
        Check.Result(832, "Avx512F.Scale(Vector512<float>, Vector512<float>)", hash);
    }

    private static void M833()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Sqrt(In.V512f32(0)));
        hash = Hash.Add(hash, Avx512F.Sqrt(In.V512f32(11)));
        Check.Result(833, "Avx512F.Sqrt(Vector512<float>)", hash);
    }

    private static void M834()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Reciprocal14(In.V512f32(0)));
        hash = Hash.Add(hash, Avx512F.Reciprocal14(In.V512f32(11)));
        Check.Result(834, "Avx512F.Reciprocal14(Vector512<float>)", hash);
    }

    private static void M835()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ReciprocalSqrt14(In.V512f32(0)));
        hash = Hash.Add(hash, Avx512F.ReciprocalSqrt14(In.V512f32(11)));
        Check.Result(835, "Avx512F.ReciprocalSqrt14(Vector512<float>)", hash);
    }

    private static void M836()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.GetExponent(In.V512f32(0)));
        hash = Hash.Add(hash, Avx512F.GetExponent(In.V512f32(11)));
        Check.Result(836, "Avx512F.GetExponent(Vector512<float>)", hash);
    }

    private static void M837()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.RoundScale(In.V512f32(0), 178));
        hash = Hash.Add(hash, Avx512F.RoundScale(In.V512f32(11), 79));
        Check.Result(837, "Avx512F.RoundScale(Vector512<float>, byte)", hash);
    }

    private static void M838()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.FusedMultiplyAdd(In.V512f32(0), In.V512f32(7), In.V512f32(14)));
        hash = Hash.Add(hash, Avx512F.FusedMultiplyAdd(In.V512f32(11), In.V512f32(18), In.V512f32(25)));
        Check.Result(838, "Avx512F.FusedMultiplyAdd(Vector512<float>, Vector512<float>, Vector512<float>)", hash);
    }

    private static void M839()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.FusedMultiplySubtract(In.V512f32(0), In.V512f32(7), In.V512f32(14)));
        hash = Hash.Add(hash, Avx512F.FusedMultiplySubtract(In.V512f32(11), In.V512f32(18), In.V512f32(25)));
        Check.Result(839, "Avx512F.FusedMultiplySubtract(Vector512<float>, Vector512<float>, Vector512<float>)", hash);
    }

    private static void M840()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.FusedMultiplyAddNegated(In.V512f32(0), In.V512f32(7), In.V512f32(14)));
        hash = Hash.Add(hash, Avx512F.FusedMultiplyAddNegated(In.V512f32(11), In.V512f32(18), In.V512f32(25)));
        Check.Result(840, "Avx512F.FusedMultiplyAddNegated(Vector512<float>, Vector512<float>, Vector512<float>)", hash);
    }

    private static void M841()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.FusedMultiplySubtractNegated(In.V512f32(0), In.V512f32(7), In.V512f32(14)));
        hash = Hash.Add(hash, Avx512F.FusedMultiplySubtractNegated(In.V512f32(11), In.V512f32(18), In.V512f32(25)));
        Check.Result(841, "Avx512F.FusedMultiplySubtractNegated(Vector512<float>, Vector512<float>, Vector512<float>)", hash);
    }

    private static void M842()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.FusedMultiplyAddSubtract(In.V512f32(0), In.V512f32(7), In.V512f32(14)));
        hash = Hash.Add(hash, Avx512F.FusedMultiplyAddSubtract(In.V512f32(11), In.V512f32(18), In.V512f32(25)));
        Check.Result(842, "Avx512F.FusedMultiplyAddSubtract(Vector512<float>, Vector512<float>, Vector512<float>)", hash);
    }

    private static void M843()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.FusedMultiplySubtractAdd(In.V512f32(0), In.V512f32(7), In.V512f32(14)));
        hash = Hash.Add(hash, Avx512F.FusedMultiplySubtractAdd(In.V512f32(11), In.V512f32(18), In.V512f32(25)));
        Check.Result(843, "Avx512F.FusedMultiplySubtractAdd(Vector512<float>, Vector512<float>, Vector512<float>)", hash);
    }

    private static void M844()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Compare(In.V512f32(0), In.V512f32(7), FloatComparisonMode.OrderedLessThanSignaling));
        hash = Hash.Add(hash, Avx512F.Compare(In.V512f32(11), In.V512f32(18), FloatComparisonMode.UnorderedNotEqualNonSignaling));
        Check.Result(844, "Avx512F.Compare(Vector512<float>, Vector512<float>, FloatComparisonMode)", hash);
    }

    private static void M845()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.BlendVariable(In.V512f32(0), In.V512f32(7), In.V512f32(14)));
        hash = Hash.Add(hash, Avx512F.BlendVariable(In.V512f32(11), In.V512f32(18), In.V512f32(25)));
        Check.Result(845, "Avx512F.BlendVariable(Vector512<float>, Vector512<float>, Vector512<float>)", hash);
    }

    private static void M846()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Shuffle(In.V512f32(0), In.V512f32(7), 179));
        hash = Hash.Add(hash, Avx512F.Shuffle(In.V512f32(11), In.V512f32(18), 80));
        Check.Result(846, "Avx512F.Shuffle(Vector512<float>, Vector512<float>, byte)", hash);
    }

    private static void M847()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Shuffle4x128(In.V512f32(0), In.V512f32(7), 179));
        hash = Hash.Add(hash, Avx512F.Shuffle4x128(In.V512f32(11), In.V512f32(18), 80));
        Check.Result(847, "Avx512F.Shuffle4x128(Vector512<float>, Vector512<float>, byte)", hash);
    }

    private static void M848()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.BroadcastScalarToVector512(In.V128f32(0)));
        hash = Hash.Add(hash, Avx512F.BroadcastScalarToVector512(In.V128f32(11)));
        Check.Result(848, "Avx512F.BroadcastScalarToVector512(Vector128<float>)", hash);
    }

    private static void M849()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Add(In.V512f64(0), In.V512f64(7)));
        hash = Hash.Add(hash, Avx512F.Add(In.V512f64(11), In.V512f64(18)));
        Check.Result(849, "Avx512F.Add(Vector512<double>, Vector512<double>)", hash);
    }

    private static void M850()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Subtract(In.V512f64(0), In.V512f64(7)));
        hash = Hash.Add(hash, Avx512F.Subtract(In.V512f64(11), In.V512f64(18)));
        Check.Result(850, "Avx512F.Subtract(Vector512<double>, Vector512<double>)", hash);
    }

    private static void M851()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Multiply(In.V512f64(0), In.V512f64(7)));
        hash = Hash.Add(hash, Avx512F.Multiply(In.V512f64(11), In.V512f64(18)));
        Check.Result(851, "Avx512F.Multiply(Vector512<double>, Vector512<double>)", hash);
    }

    private static void M852()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Divide(In.V512f64(0), In.V512f64(7)));
        hash = Hash.Add(hash, Avx512F.Divide(In.V512f64(11), In.V512f64(18)));
        Check.Result(852, "Avx512F.Divide(Vector512<double>, Vector512<double>)", hash);
    }

    private static void M853()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Min(In.V512f64(0), In.V512f64(7)));
        hash = Hash.Add(hash, Avx512F.Min(In.V512f64(11), In.V512f64(18)));
        Check.Result(853, "Avx512F.Min(Vector512<double>, Vector512<double>)", hash);
    }

    private static void M854()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Max(In.V512f64(0), In.V512f64(7)));
        hash = Hash.Add(hash, Avx512F.Max(In.V512f64(11), In.V512f64(18)));
        Check.Result(854, "Avx512F.Max(Vector512<double>, Vector512<double>)", hash);
    }

    private static void M855()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.UnpackHigh(In.V512f64(0), In.V512f64(7)));
        hash = Hash.Add(hash, Avx512F.UnpackHigh(In.V512f64(11), In.V512f64(18)));
        Check.Result(855, "Avx512F.UnpackHigh(Vector512<double>, Vector512<double>)", hash);
    }

    private static void M856()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.UnpackLow(In.V512f64(0), In.V512f64(7)));
        hash = Hash.Add(hash, Avx512F.UnpackLow(In.V512f64(11), In.V512f64(18)));
        Check.Result(856, "Avx512F.UnpackLow(Vector512<double>, Vector512<double>)", hash);
    }

    private static void M857()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Scale(In.V512f64(0), In.V512f64(7)));
        hash = Hash.Add(hash, Avx512F.Scale(In.V512f64(11), In.V512f64(18)));
        Check.Result(857, "Avx512F.Scale(Vector512<double>, Vector512<double>)", hash);
    }

    private static void M858()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Sqrt(In.V512f64(0)));
        hash = Hash.Add(hash, Avx512F.Sqrt(In.V512f64(11)));
        Check.Result(858, "Avx512F.Sqrt(Vector512<double>)", hash);
    }

    private static void M859()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Reciprocal14(In.V512f64(0)));
        hash = Hash.Add(hash, Avx512F.Reciprocal14(In.V512f64(11)));
        Check.Result(859, "Avx512F.Reciprocal14(Vector512<double>)", hash);
    }

    private static void M860()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ReciprocalSqrt14(In.V512f64(0)));
        hash = Hash.Add(hash, Avx512F.ReciprocalSqrt14(In.V512f64(11)));
        Check.Result(860, "Avx512F.ReciprocalSqrt14(Vector512<double>)", hash);
    }

    private static void M861()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.GetExponent(In.V512f64(0)));
        hash = Hash.Add(hash, Avx512F.GetExponent(In.V512f64(11)));
        Check.Result(861, "Avx512F.GetExponent(Vector512<double>)", hash);
    }

    private static void M862()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.RoundScale(In.V512f64(0), 178));
        hash = Hash.Add(hash, Avx512F.RoundScale(In.V512f64(11), 79));
        Check.Result(862, "Avx512F.RoundScale(Vector512<double>, byte)", hash);
    }

    private static void M863()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.FusedMultiplyAdd(In.V512f64(0), In.V512f64(7), In.V512f64(14)));
        hash = Hash.Add(hash, Avx512F.FusedMultiplyAdd(In.V512f64(11), In.V512f64(18), In.V512f64(25)));
        Check.Result(863, "Avx512F.FusedMultiplyAdd(Vector512<double>, Vector512<double>, Vector512<double>)", hash);
    }

    private static void M864()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.FusedMultiplySubtract(In.V512f64(0), In.V512f64(7), In.V512f64(14)));
        hash = Hash.Add(hash, Avx512F.FusedMultiplySubtract(In.V512f64(11), In.V512f64(18), In.V512f64(25)));
        Check.Result(864, "Avx512F.FusedMultiplySubtract(Vector512<double>, Vector512<double>, Vector512<double>)", hash);
    }

    private static void M865()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.FusedMultiplyAddNegated(In.V512f64(0), In.V512f64(7), In.V512f64(14)));
        hash = Hash.Add(hash, Avx512F.FusedMultiplyAddNegated(In.V512f64(11), In.V512f64(18), In.V512f64(25)));
        Check.Result(865, "Avx512F.FusedMultiplyAddNegated(Vector512<double>, Vector512<double>, Vector512<double>)", hash);
    }

    private static void M866()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.FusedMultiplySubtractNegated(In.V512f64(0), In.V512f64(7), In.V512f64(14)));
        hash = Hash.Add(hash, Avx512F.FusedMultiplySubtractNegated(In.V512f64(11), In.V512f64(18), In.V512f64(25)));
        Check.Result(866, "Avx512F.FusedMultiplySubtractNegated(Vector512<double>, Vector512<double>, Vector512<double>)", hash);
    }

    private static void M867()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.FusedMultiplyAddSubtract(In.V512f64(0), In.V512f64(7), In.V512f64(14)));
        hash = Hash.Add(hash, Avx512F.FusedMultiplyAddSubtract(In.V512f64(11), In.V512f64(18), In.V512f64(25)));
        Check.Result(867, "Avx512F.FusedMultiplyAddSubtract(Vector512<double>, Vector512<double>, Vector512<double>)", hash);
    }

    private static void M868()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.FusedMultiplySubtractAdd(In.V512f64(0), In.V512f64(7), In.V512f64(14)));
        hash = Hash.Add(hash, Avx512F.FusedMultiplySubtractAdd(In.V512f64(11), In.V512f64(18), In.V512f64(25)));
        Check.Result(868, "Avx512F.FusedMultiplySubtractAdd(Vector512<double>, Vector512<double>, Vector512<double>)", hash);
    }

    private static void M869()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Compare(In.V512f64(0), In.V512f64(7), FloatComparisonMode.OrderedLessThanSignaling));
        hash = Hash.Add(hash, Avx512F.Compare(In.V512f64(11), In.V512f64(18), FloatComparisonMode.UnorderedNotEqualNonSignaling));
        Check.Result(869, "Avx512F.Compare(Vector512<double>, Vector512<double>, FloatComparisonMode)", hash);
    }

    private static void M870()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.BlendVariable(In.V512f64(0), In.V512f64(7), In.V512f64(14)));
        hash = Hash.Add(hash, Avx512F.BlendVariable(In.V512f64(11), In.V512f64(18), In.V512f64(25)));
        Check.Result(870, "Avx512F.BlendVariable(Vector512<double>, Vector512<double>, Vector512<double>)", hash);
    }

    private static void M871()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Shuffle(In.V512f64(0), In.V512f64(7), 179));
        hash = Hash.Add(hash, Avx512F.Shuffle(In.V512f64(11), In.V512f64(18), 80));
        Check.Result(871, "Avx512F.Shuffle(Vector512<double>, Vector512<double>, byte)", hash);
    }

    private static void M872()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Shuffle4x128(In.V512f64(0), In.V512f64(7), 179));
        hash = Hash.Add(hash, Avx512F.Shuffle4x128(In.V512f64(11), In.V512f64(18), 80));
        Check.Result(872, "Avx512F.Shuffle4x128(Vector512<double>, Vector512<double>, byte)", hash);
    }

    private static void M873()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.BroadcastScalarToVector512(In.V128f64(0)));
        hash = Hash.Add(hash, Avx512F.BroadcastScalarToVector512(In.V128f64(11)));
        Check.Result(873, "Avx512F.BroadcastScalarToVector512(Vector128<double>)", hash);
    }

    private static void M874()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Permute4x32(In.V512f32(0), 178));
        hash = Hash.Add(hash, Avx512F.Permute4x32(In.V512f32(11), 79));
        Check.Result(874, "Avx512F.Permute4x32(Vector512<float>, byte)", hash);
    }

    private static void M875()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Permute2x64(In.V512f64(0), 178));
        hash = Hash.Add(hash, Avx512F.Permute2x64(In.V512f64(11), 79));
        Check.Result(875, "Avx512F.Permute2x64(Vector512<double>, byte)", hash);
    }

    private static void M876()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Permute4x64(In.V512f64(0), 178));
        hash = Hash.Add(hash, Avx512F.Permute4x64(In.V512f64(11), 79));
        Check.Result(876, "Avx512F.Permute4x64(Vector512<double>, byte)", hash);
    }

    private static void M877()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Permute4x64(In.V512i64(0), 178));
        hash = Hash.Add(hash, Avx512F.Permute4x64(In.V512i64(11), 79));
        Check.Result(877, "Avx512F.Permute4x64(Vector512<long>, byte)", hash);
    }

    private static void M878()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Permute4x64(In.V512u64(0), 178));
        hash = Hash.Add(hash, Avx512F.Permute4x64(In.V512u64(11), 79));
        Check.Result(878, "Avx512F.Permute4x64(Vector512<ulong>, byte)", hash);
    }

    private static void M879()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.PermuteVar4x32(In.V512f32(0), In.V512i32(7)));
        hash = Hash.Add(hash, Avx512F.PermuteVar4x32(In.V512f32(11), In.V512i32(18)));
        Check.Result(879, "Avx512F.PermuteVar4x32(Vector512<float>, Vector512<int>)", hash);
    }

    private static void M880()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.PermuteVar2x64(In.V512f64(0), In.V512i64(7)));
        hash = Hash.Add(hash, Avx512F.PermuteVar2x64(In.V512f64(11), In.V512i64(18)));
        Check.Result(880, "Avx512F.PermuteVar2x64(Vector512<double>, Vector512<long>)", hash);
    }

    private static void M881()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.PermuteVar16x32(In.V512i32(0), In.V512i32(7)));
        hash = Hash.Add(hash, Avx512F.PermuteVar16x32(In.V512i32(11), In.V512i32(18)));
        Check.Result(881, "Avx512F.PermuteVar16x32(Vector512<int>, Vector512<int>)", hash);
    }

    private static void M882()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.PermuteVar16x32(In.V512u32(0), In.V512u32(7)));
        hash = Hash.Add(hash, Avx512F.PermuteVar16x32(In.V512u32(11), In.V512u32(18)));
        Check.Result(882, "Avx512F.PermuteVar16x32(Vector512<uint>, Vector512<uint>)", hash);
    }

    private static void M883()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.PermuteVar16x32(In.V512f32(0), In.V512i32(7)));
        hash = Hash.Add(hash, Avx512F.PermuteVar16x32(In.V512f32(11), In.V512i32(18)));
        Check.Result(883, "Avx512F.PermuteVar16x32(Vector512<float>, Vector512<int>)", hash);
    }

    private static void M884()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.PermuteVar8x64(In.V512i64(0), In.V512i64(7)));
        hash = Hash.Add(hash, Avx512F.PermuteVar8x64(In.V512i64(11), In.V512i64(18)));
        Check.Result(884, "Avx512F.PermuteVar8x64(Vector512<long>, Vector512<long>)", hash);
    }

    private static void M885()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.PermuteVar8x64(In.V512u64(0), In.V512u64(7)));
        hash = Hash.Add(hash, Avx512F.PermuteVar8x64(In.V512u64(11), In.V512u64(18)));
        Check.Result(885, "Avx512F.PermuteVar8x64(Vector512<ulong>, Vector512<ulong>)", hash);
    }

    private static void M886()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.PermuteVar8x64(In.V512f64(0), In.V512i64(7)));
        hash = Hash.Add(hash, Avx512F.PermuteVar8x64(In.V512f64(11), In.V512i64(18)));
        Check.Result(886, "Avx512F.PermuteVar8x64(Vector512<double>, Vector512<long>)", hash);
    }

    private static void M887()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.PermuteVar16x32x2(In.V512i32(0), In.V512i32(7), In.V512i32(14)));
        hash = Hash.Add(hash, Avx512F.PermuteVar16x32x2(In.V512i32(11), In.V512i32(18), In.V512i32(25)));
        Check.Result(887, "Avx512F.PermuteVar16x32x2(Vector512<int>, Vector512<int>, Vector512<int>)", hash);
    }

    private static void M888()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.PermuteVar16x32x2(In.V512u32(0), In.V512u32(7), In.V512u32(14)));
        hash = Hash.Add(hash, Avx512F.PermuteVar16x32x2(In.V512u32(11), In.V512u32(18), In.V512u32(25)));
        Check.Result(888, "Avx512F.PermuteVar16x32x2(Vector512<uint>, Vector512<uint>, Vector512<uint>)", hash);
    }

    private static void M889()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.PermuteVar16x32x2(In.V512f32(0), In.V512i32(7), In.V512f32(14)));
        hash = Hash.Add(hash, Avx512F.PermuteVar16x32x2(In.V512f32(11), In.V512i32(18), In.V512f32(25)));
        Check.Result(889, "Avx512F.PermuteVar16x32x2(Vector512<float>, Vector512<int>, Vector512<float>)", hash);
    }

    private static void M890()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.PermuteVar8x64x2(In.V512i64(0), In.V512i64(7), In.V512i64(14)));
        hash = Hash.Add(hash, Avx512F.PermuteVar8x64x2(In.V512i64(11), In.V512i64(18), In.V512i64(25)));
        Check.Result(890, "Avx512F.PermuteVar8x64x2(Vector512<long>, Vector512<long>, Vector512<long>)", hash);
    }

    private static void M891()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.PermuteVar8x64x2(In.V512u64(0), In.V512u64(7), In.V512u64(14)));
        hash = Hash.Add(hash, Avx512F.PermuteVar8x64x2(In.V512u64(11), In.V512u64(18), In.V512u64(25)));
        Check.Result(891, "Avx512F.PermuteVar8x64x2(Vector512<ulong>, Vector512<ulong>, Vector512<ulong>)", hash);
    }

    private static void M892()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.PermuteVar8x64x2(In.V512f64(0), In.V512i64(7), In.V512f64(14)));
        hash = Hash.Add(hash, Avx512F.PermuteVar8x64x2(In.V512f64(11), In.V512i64(18), In.V512f64(25)));
        Check.Result(892, "Avx512F.PermuteVar8x64x2(Vector512<double>, Vector512<long>, Vector512<double>)", hash);
    }

    private static void M893()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.DuplicateEvenIndexed(In.V512f32(0)));
        hash = Hash.Add(hash, Avx512F.DuplicateEvenIndexed(In.V512f32(11)));
        Check.Result(893, "Avx512F.DuplicateEvenIndexed(Vector512<float>)", hash);
    }

    private static void M894()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.DuplicateEvenIndexed(In.V512f64(0)));
        hash = Hash.Add(hash, Avx512F.DuplicateEvenIndexed(In.V512f64(11)));
        Check.Result(894, "Avx512F.DuplicateEvenIndexed(Vector512<double>)", hash);
    }

    private static void M895()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.DuplicateOddIndexed(In.V512f32(0)));
        hash = Hash.Add(hash, Avx512F.DuplicateOddIndexed(In.V512f32(11)));
        Check.Result(895, "Avx512F.DuplicateOddIndexed(Vector512<float>)", hash);
    }

    private static void M896()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Add(In.V512i32(0), In.V512i32(7)));
        hash = Hash.Add(hash, Avx512F.Add(In.V512i32(11), In.V512i32(18)));
        Check.Result(896, "Avx512F.Add(Vector512<int>, Vector512<int>)", hash);
    }

    private static void M897()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Add(In.V512u32(0), In.V512u32(7)));
        hash = Hash.Add(hash, Avx512F.Add(In.V512u32(11), In.V512u32(18)));
        Check.Result(897, "Avx512F.Add(Vector512<uint>, Vector512<uint>)", hash);
    }

    private static void M898()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Add(In.V512i64(0), In.V512i64(7)));
        hash = Hash.Add(hash, Avx512F.Add(In.V512i64(11), In.V512i64(18)));
        Check.Result(898, "Avx512F.Add(Vector512<long>, Vector512<long>)", hash);
    }

    private static void M899()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Add(In.V512u64(0), In.V512u64(7)));
        hash = Hash.Add(hash, Avx512F.Add(In.V512u64(11), In.V512u64(18)));
        Check.Result(899, "Avx512F.Add(Vector512<ulong>, Vector512<ulong>)", hash);
    }

    private static void M900()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Subtract(In.V512i32(0), In.V512i32(7)));
        hash = Hash.Add(hash, Avx512F.Subtract(In.V512i32(11), In.V512i32(18)));
        Check.Result(900, "Avx512F.Subtract(Vector512<int>, Vector512<int>)", hash);
    }

    private static void M901()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Subtract(In.V512u32(0), In.V512u32(7)));
        hash = Hash.Add(hash, Avx512F.Subtract(In.V512u32(11), In.V512u32(18)));
        Check.Result(901, "Avx512F.Subtract(Vector512<uint>, Vector512<uint>)", hash);
    }

    private static void M902()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Subtract(In.V512i64(0), In.V512i64(7)));
        hash = Hash.Add(hash, Avx512F.Subtract(In.V512i64(11), In.V512i64(18)));
        Check.Result(902, "Avx512F.Subtract(Vector512<long>, Vector512<long>)", hash);
    }

    private static void M903()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Subtract(In.V512u64(0), In.V512u64(7)));
        hash = Hash.Add(hash, Avx512F.Subtract(In.V512u64(11), In.V512u64(18)));
        Check.Result(903, "Avx512F.Subtract(Vector512<ulong>, Vector512<ulong>)", hash);
    }

    private static void M904()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.And(In.V512i8(0), In.V512i8(7)));
        hash = Hash.Add(hash, Avx512F.And(In.V512i8(11), In.V512i8(18)));
        Check.Result(904, "Avx512F.And(Vector512<sbyte>, Vector512<sbyte>)", hash);
    }

    private static void M905()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.And(In.V512u8(0), In.V512u8(7)));
        hash = Hash.Add(hash, Avx512F.And(In.V512u8(11), In.V512u8(18)));
        Check.Result(905, "Avx512F.And(Vector512<byte>, Vector512<byte>)", hash);
    }

    private static void M906()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.And(In.V512i16(0), In.V512i16(7)));
        hash = Hash.Add(hash, Avx512F.And(In.V512i16(11), In.V512i16(18)));
        Check.Result(906, "Avx512F.And(Vector512<short>, Vector512<short>)", hash);
    }

    private static void M907()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.And(In.V512u16(0), In.V512u16(7)));
        hash = Hash.Add(hash, Avx512F.And(In.V512u16(11), In.V512u16(18)));
        Check.Result(907, "Avx512F.And(Vector512<ushort>, Vector512<ushort>)", hash);
    }

    private static void M908()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.And(In.V512i32(0), In.V512i32(7)));
        hash = Hash.Add(hash, Avx512F.And(In.V512i32(11), In.V512i32(18)));
        Check.Result(908, "Avx512F.And(Vector512<int>, Vector512<int>)", hash);
    }

    private static void M909()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.And(In.V512u32(0), In.V512u32(7)));
        hash = Hash.Add(hash, Avx512F.And(In.V512u32(11), In.V512u32(18)));
        Check.Result(909, "Avx512F.And(Vector512<uint>, Vector512<uint>)", hash);
    }

    private static void M910()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.And(In.V512i64(0), In.V512i64(7)));
        hash = Hash.Add(hash, Avx512F.And(In.V512i64(11), In.V512i64(18)));
        Check.Result(910, "Avx512F.And(Vector512<long>, Vector512<long>)", hash);
    }

    private static void M911()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.And(In.V512u64(0), In.V512u64(7)));
        hash = Hash.Add(hash, Avx512F.And(In.V512u64(11), In.V512u64(18)));
        Check.Result(911, "Avx512F.And(Vector512<ulong>, Vector512<ulong>)", hash);
    }

    private static void M912()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Or(In.V512i8(0), In.V512i8(7)));
        hash = Hash.Add(hash, Avx512F.Or(In.V512i8(11), In.V512i8(18)));
        Check.Result(912, "Avx512F.Or(Vector512<sbyte>, Vector512<sbyte>)", hash);
    }

    private static void M913()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Or(In.V512u8(0), In.V512u8(7)));
        hash = Hash.Add(hash, Avx512F.Or(In.V512u8(11), In.V512u8(18)));
        Check.Result(913, "Avx512F.Or(Vector512<byte>, Vector512<byte>)", hash);
    }

    private static void M914()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Or(In.V512i16(0), In.V512i16(7)));
        hash = Hash.Add(hash, Avx512F.Or(In.V512i16(11), In.V512i16(18)));
        Check.Result(914, "Avx512F.Or(Vector512<short>, Vector512<short>)", hash);
    }

    private static void M915()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Or(In.V512u16(0), In.V512u16(7)));
        hash = Hash.Add(hash, Avx512F.Or(In.V512u16(11), In.V512u16(18)));
        Check.Result(915, "Avx512F.Or(Vector512<ushort>, Vector512<ushort>)", hash);
    }

    private static void M916()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Or(In.V512i32(0), In.V512i32(7)));
        hash = Hash.Add(hash, Avx512F.Or(In.V512i32(11), In.V512i32(18)));
        Check.Result(916, "Avx512F.Or(Vector512<int>, Vector512<int>)", hash);
    }

    private static void M917()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Or(In.V512u32(0), In.V512u32(7)));
        hash = Hash.Add(hash, Avx512F.Or(In.V512u32(11), In.V512u32(18)));
        Check.Result(917, "Avx512F.Or(Vector512<uint>, Vector512<uint>)", hash);
    }

    private static void M918()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Or(In.V512i64(0), In.V512i64(7)));
        hash = Hash.Add(hash, Avx512F.Or(In.V512i64(11), In.V512i64(18)));
        Check.Result(918, "Avx512F.Or(Vector512<long>, Vector512<long>)", hash);
    }

    private static void M919()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Or(In.V512u64(0), In.V512u64(7)));
        hash = Hash.Add(hash, Avx512F.Or(In.V512u64(11), In.V512u64(18)));
        Check.Result(919, "Avx512F.Or(Vector512<ulong>, Vector512<ulong>)", hash);
    }

    private static void M920()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Xor(In.V512i8(0), In.V512i8(7)));
        hash = Hash.Add(hash, Avx512F.Xor(In.V512i8(11), In.V512i8(18)));
        Check.Result(920, "Avx512F.Xor(Vector512<sbyte>, Vector512<sbyte>)", hash);
    }

    private static void M921()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Xor(In.V512u8(0), In.V512u8(7)));
        hash = Hash.Add(hash, Avx512F.Xor(In.V512u8(11), In.V512u8(18)));
        Check.Result(921, "Avx512F.Xor(Vector512<byte>, Vector512<byte>)", hash);
    }

    private static void M922()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Xor(In.V512i16(0), In.V512i16(7)));
        hash = Hash.Add(hash, Avx512F.Xor(In.V512i16(11), In.V512i16(18)));
        Check.Result(922, "Avx512F.Xor(Vector512<short>, Vector512<short>)", hash);
    }

    private static void M923()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Xor(In.V512u16(0), In.V512u16(7)));
        hash = Hash.Add(hash, Avx512F.Xor(In.V512u16(11), In.V512u16(18)));
        Check.Result(923, "Avx512F.Xor(Vector512<ushort>, Vector512<ushort>)", hash);
    }

    private static void M924()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Xor(In.V512i32(0), In.V512i32(7)));
        hash = Hash.Add(hash, Avx512F.Xor(In.V512i32(11), In.V512i32(18)));
        Check.Result(924, "Avx512F.Xor(Vector512<int>, Vector512<int>)", hash);
    }

    private static void M925()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Xor(In.V512u32(0), In.V512u32(7)));
        hash = Hash.Add(hash, Avx512F.Xor(In.V512u32(11), In.V512u32(18)));
        Check.Result(925, "Avx512F.Xor(Vector512<uint>, Vector512<uint>)", hash);
    }

    private static void M926()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Xor(In.V512i64(0), In.V512i64(7)));
        hash = Hash.Add(hash, Avx512F.Xor(In.V512i64(11), In.V512i64(18)));
        Check.Result(926, "Avx512F.Xor(Vector512<long>, Vector512<long>)", hash);
    }

    private static void M927()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Xor(In.V512u64(0), In.V512u64(7)));
        hash = Hash.Add(hash, Avx512F.Xor(In.V512u64(11), In.V512u64(18)));
        Check.Result(927, "Avx512F.Xor(Vector512<ulong>, Vector512<ulong>)", hash);
    }

    private static void M928()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.AndNot(In.V512i8(0), In.V512i8(7)));
        hash = Hash.Add(hash, Avx512F.AndNot(In.V512i8(11), In.V512i8(18)));
        Check.Result(928, "Avx512F.AndNot(Vector512<sbyte>, Vector512<sbyte>)", hash);
    }

    private static void M929()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.AndNot(In.V512u8(0), In.V512u8(7)));
        hash = Hash.Add(hash, Avx512F.AndNot(In.V512u8(11), In.V512u8(18)));
        Check.Result(929, "Avx512F.AndNot(Vector512<byte>, Vector512<byte>)", hash);
    }

    private static void M930()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.AndNot(In.V512i16(0), In.V512i16(7)));
        hash = Hash.Add(hash, Avx512F.AndNot(In.V512i16(11), In.V512i16(18)));
        Check.Result(930, "Avx512F.AndNot(Vector512<short>, Vector512<short>)", hash);
    }

    private static void M931()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.AndNot(In.V512u16(0), In.V512u16(7)));
        hash = Hash.Add(hash, Avx512F.AndNot(In.V512u16(11), In.V512u16(18)));
        Check.Result(931, "Avx512F.AndNot(Vector512<ushort>, Vector512<ushort>)", hash);
    }

    private static void M932()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.AndNot(In.V512i32(0), In.V512i32(7)));
        hash = Hash.Add(hash, Avx512F.AndNot(In.V512i32(11), In.V512i32(18)));
        Check.Result(932, "Avx512F.AndNot(Vector512<int>, Vector512<int>)", hash);
    }

    private static void M933()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.AndNot(In.V512u32(0), In.V512u32(7)));
        hash = Hash.Add(hash, Avx512F.AndNot(In.V512u32(11), In.V512u32(18)));
        Check.Result(933, "Avx512F.AndNot(Vector512<uint>, Vector512<uint>)", hash);
    }

    private static void M934()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.AndNot(In.V512i64(0), In.V512i64(7)));
        hash = Hash.Add(hash, Avx512F.AndNot(In.V512i64(11), In.V512i64(18)));
        Check.Result(934, "Avx512F.AndNot(Vector512<long>, Vector512<long>)", hash);
    }

    private static void M935()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.AndNot(In.V512u64(0), In.V512u64(7)));
        hash = Hash.Add(hash, Avx512F.AndNot(In.V512u64(11), In.V512u64(18)));
        Check.Result(935, "Avx512F.AndNot(Vector512<ulong>, Vector512<ulong>)", hash);
    }

    private static void M936()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Abs(In.V512i32(0)));
        hash = Hash.Add(hash, Avx512F.Abs(In.V512i32(11)));
        Check.Result(936, "Avx512F.Abs(Vector512<int>)", hash);
    }

    private static void M937()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Abs(In.V512i64(0)));
        hash = Hash.Add(hash, Avx512F.Abs(In.V512i64(11)));
        Check.Result(937, "Avx512F.Abs(Vector512<long>)", hash);
    }

    private static void M938()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Max(In.V512i32(0), In.V512i32(7)));
        hash = Hash.Add(hash, Avx512F.Max(In.V512i32(11), In.V512i32(18)));
        Check.Result(938, "Avx512F.Max(Vector512<int>, Vector512<int>)", hash);
    }

    private static void M939()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Max(In.V512u32(0), In.V512u32(7)));
        hash = Hash.Add(hash, Avx512F.Max(In.V512u32(11), In.V512u32(18)));
        Check.Result(939, "Avx512F.Max(Vector512<uint>, Vector512<uint>)", hash);
    }

    private static void M940()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Max(In.V512i64(0), In.V512i64(7)));
        hash = Hash.Add(hash, Avx512F.Max(In.V512i64(11), In.V512i64(18)));
        Check.Result(940, "Avx512F.Max(Vector512<long>, Vector512<long>)", hash);
    }

    private static void M941()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Max(In.V512u64(0), In.V512u64(7)));
        hash = Hash.Add(hash, Avx512F.Max(In.V512u64(11), In.V512u64(18)));
        Check.Result(941, "Avx512F.Max(Vector512<ulong>, Vector512<ulong>)", hash);
    }

    private static void M942()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Min(In.V512i32(0), In.V512i32(7)));
        hash = Hash.Add(hash, Avx512F.Min(In.V512i32(11), In.V512i32(18)));
        Check.Result(942, "Avx512F.Min(Vector512<int>, Vector512<int>)", hash);
    }

    private static void M943()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Min(In.V512u32(0), In.V512u32(7)));
        hash = Hash.Add(hash, Avx512F.Min(In.V512u32(11), In.V512u32(18)));
        Check.Result(943, "Avx512F.Min(Vector512<uint>, Vector512<uint>)", hash);
    }

    private static void M944()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Min(In.V512i64(0), In.V512i64(7)));
        hash = Hash.Add(hash, Avx512F.Min(In.V512i64(11), In.V512i64(18)));
        Check.Result(944, "Avx512F.Min(Vector512<long>, Vector512<long>)", hash);
    }

    private static void M945()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Min(In.V512u64(0), In.V512u64(7)));
        hash = Hash.Add(hash, Avx512F.Min(In.V512u64(11), In.V512u64(18)));
        Check.Result(945, "Avx512F.Min(Vector512<ulong>, Vector512<ulong>)", hash);
    }

    private static void M946()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.MultiplyLow(In.V512i32(0), In.V512i32(7)));
        hash = Hash.Add(hash, Avx512F.MultiplyLow(In.V512i32(11), In.V512i32(18)));
        Check.Result(946, "Avx512F.MultiplyLow(Vector512<int>, Vector512<int>)", hash);
    }

    private static void M947()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.MultiplyLow(In.V512u32(0), In.V512u32(7)));
        hash = Hash.Add(hash, Avx512F.MultiplyLow(In.V512u32(11), In.V512u32(18)));
        Check.Result(947, "Avx512F.MultiplyLow(Vector512<uint>, Vector512<uint>)", hash);
    }

    private static void M948()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Multiply(In.V512i32(0), In.V512i32(7)));
        hash = Hash.Add(hash, Avx512F.Multiply(In.V512i32(11), In.V512i32(18)));
        Check.Result(948, "Avx512F.Multiply(Vector512<int>, Vector512<int>)", hash);
    }

    private static void M949()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Multiply(In.V512u32(0), In.V512u32(7)));
        hash = Hash.Add(hash, Avx512F.Multiply(In.V512u32(11), In.V512u32(18)));
        Check.Result(949, "Avx512F.Multiply(Vector512<uint>, Vector512<uint>)", hash);
    }

    private static void M950()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.CompareEqual(In.V512i32(0), In.V512i32(7)));
        hash = Hash.Add(hash, Avx512F.CompareEqual(In.V512i32(11), In.V512i32(18)));
        Check.Result(950, "Avx512F.CompareEqual(Vector512<int>, Vector512<int>)", hash);
    }

    private static void M951()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.CompareEqual(In.V512u32(0), In.V512u32(7)));
        hash = Hash.Add(hash, Avx512F.CompareEqual(In.V512u32(11), In.V512u32(18)));
        Check.Result(951, "Avx512F.CompareEqual(Vector512<uint>, Vector512<uint>)", hash);
    }

    private static void M952()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.CompareEqual(In.V512i64(0), In.V512i64(7)));
        hash = Hash.Add(hash, Avx512F.CompareEqual(In.V512i64(11), In.V512i64(18)));
        Check.Result(952, "Avx512F.CompareEqual(Vector512<long>, Vector512<long>)", hash);
    }

    private static void M953()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.CompareEqual(In.V512u64(0), In.V512u64(7)));
        hash = Hash.Add(hash, Avx512F.CompareEqual(In.V512u64(11), In.V512u64(18)));
        Check.Result(953, "Avx512F.CompareEqual(Vector512<ulong>, Vector512<ulong>)", hash);
    }

    private static void M954()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.CompareGreaterThan(In.V512i32(0), In.V512i32(7)));
        hash = Hash.Add(hash, Avx512F.CompareGreaterThan(In.V512i32(11), In.V512i32(18)));
        Check.Result(954, "Avx512F.CompareGreaterThan(Vector512<int>, Vector512<int>)", hash);
    }

    private static void M955()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.CompareGreaterThan(In.V512u32(0), In.V512u32(7)));
        hash = Hash.Add(hash, Avx512F.CompareGreaterThan(In.V512u32(11), In.V512u32(18)));
        Check.Result(955, "Avx512F.CompareGreaterThan(Vector512<uint>, Vector512<uint>)", hash);
    }

    private static void M956()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.CompareGreaterThan(In.V512i64(0), In.V512i64(7)));
        hash = Hash.Add(hash, Avx512F.CompareGreaterThan(In.V512i64(11), In.V512i64(18)));
        Check.Result(956, "Avx512F.CompareGreaterThan(Vector512<long>, Vector512<long>)", hash);
    }

    private static void M957()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.CompareGreaterThan(In.V512u64(0), In.V512u64(7)));
        hash = Hash.Add(hash, Avx512F.CompareGreaterThan(In.V512u64(11), In.V512u64(18)));
        Check.Result(957, "Avx512F.CompareGreaterThan(Vector512<ulong>, Vector512<ulong>)", hash);
    }

    private static void M958()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.CompareGreaterThanOrEqual(In.V512i32(0), In.V512i32(7)));
        hash = Hash.Add(hash, Avx512F.CompareGreaterThanOrEqual(In.V512i32(11), In.V512i32(18)));
        Check.Result(958, "Avx512F.CompareGreaterThanOrEqual(Vector512<int>, Vector512<int>)", hash);
    }

    private static void M959()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.CompareGreaterThanOrEqual(In.V512u32(0), In.V512u32(7)));
        hash = Hash.Add(hash, Avx512F.CompareGreaterThanOrEqual(In.V512u32(11), In.V512u32(18)));
        Check.Result(959, "Avx512F.CompareGreaterThanOrEqual(Vector512<uint>, Vector512<uint>)", hash);
    }

    private static void M960()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.CompareGreaterThanOrEqual(In.V512i64(0), In.V512i64(7)));
        hash = Hash.Add(hash, Avx512F.CompareGreaterThanOrEqual(In.V512i64(11), In.V512i64(18)));
        Check.Result(960, "Avx512F.CompareGreaterThanOrEqual(Vector512<long>, Vector512<long>)", hash);
    }

    private static void M961()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.CompareGreaterThanOrEqual(In.V512u64(0), In.V512u64(7)));
        hash = Hash.Add(hash, Avx512F.CompareGreaterThanOrEqual(In.V512u64(11), In.V512u64(18)));
        Check.Result(961, "Avx512F.CompareGreaterThanOrEqual(Vector512<ulong>, Vector512<ulong>)", hash);
    }

    private static void M962()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.CompareLessThan(In.V512i32(0), In.V512i32(7)));
        hash = Hash.Add(hash, Avx512F.CompareLessThan(In.V512i32(11), In.V512i32(18)));
        Check.Result(962, "Avx512F.CompareLessThan(Vector512<int>, Vector512<int>)", hash);
    }

    private static void M963()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.CompareLessThan(In.V512u32(0), In.V512u32(7)));
        hash = Hash.Add(hash, Avx512F.CompareLessThan(In.V512u32(11), In.V512u32(18)));
        Check.Result(963, "Avx512F.CompareLessThan(Vector512<uint>, Vector512<uint>)", hash);
    }

    private static void M964()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.CompareLessThan(In.V512i64(0), In.V512i64(7)));
        hash = Hash.Add(hash, Avx512F.CompareLessThan(In.V512i64(11), In.V512i64(18)));
        Check.Result(964, "Avx512F.CompareLessThan(Vector512<long>, Vector512<long>)", hash);
    }

    private static void M965()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.CompareLessThan(In.V512u64(0), In.V512u64(7)));
        hash = Hash.Add(hash, Avx512F.CompareLessThan(In.V512u64(11), In.V512u64(18)));
        Check.Result(965, "Avx512F.CompareLessThan(Vector512<ulong>, Vector512<ulong>)", hash);
    }

    private static void M966()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.CompareLessThanOrEqual(In.V512i32(0), In.V512i32(7)));
        hash = Hash.Add(hash, Avx512F.CompareLessThanOrEqual(In.V512i32(11), In.V512i32(18)));
        Check.Result(966, "Avx512F.CompareLessThanOrEqual(Vector512<int>, Vector512<int>)", hash);
    }

    private static void M967()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.CompareLessThanOrEqual(In.V512u32(0), In.V512u32(7)));
        hash = Hash.Add(hash, Avx512F.CompareLessThanOrEqual(In.V512u32(11), In.V512u32(18)));
        Check.Result(967, "Avx512F.CompareLessThanOrEqual(Vector512<uint>, Vector512<uint>)", hash);
    }

    private static void M968()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.CompareLessThanOrEqual(In.V512i64(0), In.V512i64(7)));
        hash = Hash.Add(hash, Avx512F.CompareLessThanOrEqual(In.V512i64(11), In.V512i64(18)));
        Check.Result(968, "Avx512F.CompareLessThanOrEqual(Vector512<long>, Vector512<long>)", hash);
    }

    private static void M969()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.CompareLessThanOrEqual(In.V512u64(0), In.V512u64(7)));
        hash = Hash.Add(hash, Avx512F.CompareLessThanOrEqual(In.V512u64(11), In.V512u64(18)));
        Check.Result(969, "Avx512F.CompareLessThanOrEqual(Vector512<ulong>, Vector512<ulong>)", hash);
    }

    private static void M970()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.CompareNotEqual(In.V512i32(0), In.V512i32(7)));
        hash = Hash.Add(hash, Avx512F.CompareNotEqual(In.V512i32(11), In.V512i32(18)));
        Check.Result(970, "Avx512F.CompareNotEqual(Vector512<int>, Vector512<int>)", hash);
    }

    private static void M971()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.CompareNotEqual(In.V512u32(0), In.V512u32(7)));
        hash = Hash.Add(hash, Avx512F.CompareNotEqual(In.V512u32(11), In.V512u32(18)));
        Check.Result(971, "Avx512F.CompareNotEqual(Vector512<uint>, Vector512<uint>)", hash);
    }

    private static void M972()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.CompareNotEqual(In.V512i64(0), In.V512i64(7)));
        hash = Hash.Add(hash, Avx512F.CompareNotEqual(In.V512i64(11), In.V512i64(18)));
        Check.Result(972, "Avx512F.CompareNotEqual(Vector512<long>, Vector512<long>)", hash);
    }

    private static void M973()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.CompareNotEqual(In.V512u64(0), In.V512u64(7)));
        hash = Hash.Add(hash, Avx512F.CompareNotEqual(In.V512u64(11), In.V512u64(18)));
        Check.Result(973, "Avx512F.CompareNotEqual(Vector512<ulong>, Vector512<ulong>)", hash);
    }

    private static void M974()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.BlendVariable(In.V512i32(0), In.V512i32(7), In.V512i32(14)));
        hash = Hash.Add(hash, Avx512F.BlendVariable(In.V512i32(11), In.V512i32(18), In.V512i32(25)));
        Check.Result(974, "Avx512F.BlendVariable(Vector512<int>, Vector512<int>, Vector512<int>)", hash);
    }

    private static void M975()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.BlendVariable(In.V512u32(0), In.V512u32(7), In.V512u32(14)));
        hash = Hash.Add(hash, Avx512F.BlendVariable(In.V512u32(11), In.V512u32(18), In.V512u32(25)));
        Check.Result(975, "Avx512F.BlendVariable(Vector512<uint>, Vector512<uint>, Vector512<uint>)", hash);
    }

    private static void M976()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.BlendVariable(In.V512i64(0), In.V512i64(7), In.V512i64(14)));
        hash = Hash.Add(hash, Avx512F.BlendVariable(In.V512i64(11), In.V512i64(18), In.V512i64(25)));
        Check.Result(976, "Avx512F.BlendVariable(Vector512<long>, Vector512<long>, Vector512<long>)", hash);
    }

    private static void M977()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.BlendVariable(In.V512u64(0), In.V512u64(7), In.V512u64(14)));
        hash = Hash.Add(hash, Avx512F.BlendVariable(In.V512u64(11), In.V512u64(18), In.V512u64(25)));
        Check.Result(977, "Avx512F.BlendVariable(Vector512<ulong>, Vector512<ulong>, Vector512<ulong>)", hash);
    }

    private static void M978()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ShiftLeftLogical(In.V512i32(0), (byte)(Data.U8[10] & 31)));
        hash = Hash.Add(hash, Avx512F.ShiftLeftLogical(In.V512i32(11), (byte)(Data.U8[21] & 31)));
        Check.Result(978, "Avx512F.ShiftLeftLogical(Vector512<int>, byte)", hash);
    }

    private static void M979()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ShiftLeftLogical(In.V512i32(0), In.Count128i32(0)));
        hash = Hash.Add(hash, Avx512F.ShiftLeftLogical(In.V512i32(11), In.Count128i32(1)));
        Check.Result(979, "Avx512F.ShiftLeftLogical(Vector512<int>, Vector128<int>)", hash);
    }

    private static void M980()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ShiftLeftLogical(In.V512u32(0), (byte)(Data.U8[10] & 31)));
        hash = Hash.Add(hash, Avx512F.ShiftLeftLogical(In.V512u32(11), (byte)(Data.U8[21] & 31)));
        Check.Result(980, "Avx512F.ShiftLeftLogical(Vector512<uint>, byte)", hash);
    }

    private static void M981()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ShiftLeftLogical(In.V512u32(0), In.Count128u32(0)));
        hash = Hash.Add(hash, Avx512F.ShiftLeftLogical(In.V512u32(11), In.Count128u32(1)));
        Check.Result(981, "Avx512F.ShiftLeftLogical(Vector512<uint>, Vector128<uint>)", hash);
    }

    private static void M982()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ShiftLeftLogical(In.V512i64(0), (byte)(Data.U8[10] & 31)));
        hash = Hash.Add(hash, Avx512F.ShiftLeftLogical(In.V512i64(11), (byte)(Data.U8[21] & 31)));
        Check.Result(982, "Avx512F.ShiftLeftLogical(Vector512<long>, byte)", hash);
    }

    private static void M983()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ShiftLeftLogical(In.V512i64(0), In.Count128i64(0)));
        hash = Hash.Add(hash, Avx512F.ShiftLeftLogical(In.V512i64(11), In.Count128i64(1)));
        Check.Result(983, "Avx512F.ShiftLeftLogical(Vector512<long>, Vector128<long>)", hash);
    }

    private static void M984()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ShiftLeftLogical(In.V512u64(0), (byte)(Data.U8[10] & 31)));
        hash = Hash.Add(hash, Avx512F.ShiftLeftLogical(In.V512u64(11), (byte)(Data.U8[21] & 31)));
        Check.Result(984, "Avx512F.ShiftLeftLogical(Vector512<ulong>, byte)", hash);
    }

    private static void M985()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ShiftLeftLogical(In.V512u64(0), In.Count128u64(0)));
        hash = Hash.Add(hash, Avx512F.ShiftLeftLogical(In.V512u64(11), In.Count128u64(1)));
        Check.Result(985, "Avx512F.ShiftLeftLogical(Vector512<ulong>, Vector128<ulong>)", hash);
    }

    private static void M986()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ShiftRightLogical(In.V512i32(0), (byte)(Data.U8[10] & 31)));
        hash = Hash.Add(hash, Avx512F.ShiftRightLogical(In.V512i32(11), (byte)(Data.U8[21] & 31)));
        Check.Result(986, "Avx512F.ShiftRightLogical(Vector512<int>, byte)", hash);
    }

    private static void M987()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ShiftRightLogical(In.V512i32(0), In.Count128i32(0)));
        hash = Hash.Add(hash, Avx512F.ShiftRightLogical(In.V512i32(11), In.Count128i32(1)));
        Check.Result(987, "Avx512F.ShiftRightLogical(Vector512<int>, Vector128<int>)", hash);
    }

    private static void M988()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ShiftRightLogical(In.V512u32(0), (byte)(Data.U8[10] & 31)));
        hash = Hash.Add(hash, Avx512F.ShiftRightLogical(In.V512u32(11), (byte)(Data.U8[21] & 31)));
        Check.Result(988, "Avx512F.ShiftRightLogical(Vector512<uint>, byte)", hash);
    }

    private static void M989()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ShiftRightLogical(In.V512u32(0), In.Count128u32(0)));
        hash = Hash.Add(hash, Avx512F.ShiftRightLogical(In.V512u32(11), In.Count128u32(1)));
        Check.Result(989, "Avx512F.ShiftRightLogical(Vector512<uint>, Vector128<uint>)", hash);
    }

    private static void M990()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ShiftRightLogical(In.V512i64(0), (byte)(Data.U8[10] & 31)));
        hash = Hash.Add(hash, Avx512F.ShiftRightLogical(In.V512i64(11), (byte)(Data.U8[21] & 31)));
        Check.Result(990, "Avx512F.ShiftRightLogical(Vector512<long>, byte)", hash);
    }

    private static void M991()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ShiftRightLogical(In.V512i64(0), In.Count128i64(0)));
        hash = Hash.Add(hash, Avx512F.ShiftRightLogical(In.V512i64(11), In.Count128i64(1)));
        Check.Result(991, "Avx512F.ShiftRightLogical(Vector512<long>, Vector128<long>)", hash);
    }

    private static void M992()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ShiftRightLogical(In.V512u64(0), (byte)(Data.U8[10] & 31)));
        hash = Hash.Add(hash, Avx512F.ShiftRightLogical(In.V512u64(11), (byte)(Data.U8[21] & 31)));
        Check.Result(992, "Avx512F.ShiftRightLogical(Vector512<ulong>, byte)", hash);
    }

    private static void M993()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ShiftRightLogical(In.V512u64(0), In.Count128u64(0)));
        hash = Hash.Add(hash, Avx512F.ShiftRightLogical(In.V512u64(11), In.Count128u64(1)));
        Check.Result(993, "Avx512F.ShiftRightLogical(Vector512<ulong>, Vector128<ulong>)", hash);
    }

    private static void M994()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ShiftRightArithmetic(In.V512i32(0), (byte)(Data.U8[10] & 31)));
        hash = Hash.Add(hash, Avx512F.ShiftRightArithmetic(In.V512i32(11), (byte)(Data.U8[21] & 31)));
        Check.Result(994, "Avx512F.ShiftRightArithmetic(Vector512<int>, byte)", hash);
    }

    private static void M995()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ShiftRightArithmetic(In.V512i32(0), In.Count128i32(0)));
        hash = Hash.Add(hash, Avx512F.ShiftRightArithmetic(In.V512i32(11), In.Count128i32(1)));
        Check.Result(995, "Avx512F.ShiftRightArithmetic(Vector512<int>, Vector128<int>)", hash);
    }

    private static void M996()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ShiftRightArithmetic(In.V512i64(0), (byte)(Data.U8[10] & 31)));
        hash = Hash.Add(hash, Avx512F.ShiftRightArithmetic(In.V512i64(11), (byte)(Data.U8[21] & 31)));
        Check.Result(996, "Avx512F.ShiftRightArithmetic(Vector512<long>, byte)", hash);
    }

    private static void M997()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ShiftRightArithmetic(In.V512i64(0), In.Count128i64(0)));
        hash = Hash.Add(hash, Avx512F.ShiftRightArithmetic(In.V512i64(11), In.Count128i64(1)));
        Check.Result(997, "Avx512F.ShiftRightArithmetic(Vector512<long>, Vector128<long>)", hash);
    }

    private static void M998()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ShiftLeftLogicalVariable(In.V512i32(0), In.Count512u32(0)));
        hash = Hash.Add(hash, Avx512F.ShiftLeftLogicalVariable(In.V512i32(11), In.Count512u32(1)));
        Check.Result(998, "Avx512F.ShiftLeftLogicalVariable(Vector512<int>, Vector512<uint>)", hash);
    }

    private static void M999()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ShiftLeftLogicalVariable(In.V512u32(0), In.Count512u32(0)));
        hash = Hash.Add(hash, Avx512F.ShiftLeftLogicalVariable(In.V512u32(11), In.Count512u32(1)));
        Check.Result(999, "Avx512F.ShiftLeftLogicalVariable(Vector512<uint>, Vector512<uint>)", hash);
    }

    private static void M1000()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ShiftLeftLogicalVariable(In.V512i64(0), In.Count512u64(0)));
        hash = Hash.Add(hash, Avx512F.ShiftLeftLogicalVariable(In.V512i64(11), In.Count512u64(1)));
        Check.Result(1000, "Avx512F.ShiftLeftLogicalVariable(Vector512<long>, Vector512<ulong>)", hash);
    }

    private static void M1001()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ShiftLeftLogicalVariable(In.V512u64(0), In.Count512u64(0)));
        hash = Hash.Add(hash, Avx512F.ShiftLeftLogicalVariable(In.V512u64(11), In.Count512u64(1)));
        Check.Result(1001, "Avx512F.ShiftLeftLogicalVariable(Vector512<ulong>, Vector512<ulong>)", hash);
    }

    private static void M1002()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ShiftRightLogicalVariable(In.V512i32(0), In.Count512u32(0)));
        hash = Hash.Add(hash, Avx512F.ShiftRightLogicalVariable(In.V512i32(11), In.Count512u32(1)));
        Check.Result(1002, "Avx512F.ShiftRightLogicalVariable(Vector512<int>, Vector512<uint>)", hash);
    }

    private static void M1003()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ShiftRightLogicalVariable(In.V512u32(0), In.Count512u32(0)));
        hash = Hash.Add(hash, Avx512F.ShiftRightLogicalVariable(In.V512u32(11), In.Count512u32(1)));
        Check.Result(1003, "Avx512F.ShiftRightLogicalVariable(Vector512<uint>, Vector512<uint>)", hash);
    }

    private static void M1004()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ShiftRightLogicalVariable(In.V512i64(0), In.Count512u64(0)));
        hash = Hash.Add(hash, Avx512F.ShiftRightLogicalVariable(In.V512i64(11), In.Count512u64(1)));
        Check.Result(1004, "Avx512F.ShiftRightLogicalVariable(Vector512<long>, Vector512<ulong>)", hash);
    }

    private static void M1005()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ShiftRightLogicalVariable(In.V512u64(0), In.Count512u64(0)));
        hash = Hash.Add(hash, Avx512F.ShiftRightLogicalVariable(In.V512u64(11), In.Count512u64(1)));
        Check.Result(1005, "Avx512F.ShiftRightLogicalVariable(Vector512<ulong>, Vector512<ulong>)", hash);
    }

    private static void M1006()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ShiftRightArithmeticVariable(In.V512i32(0), In.Count512u32(0)));
        hash = Hash.Add(hash, Avx512F.ShiftRightArithmeticVariable(In.V512i32(11), In.Count512u32(1)));
        Check.Result(1006, "Avx512F.ShiftRightArithmeticVariable(Vector512<int>, Vector512<uint>)", hash);
    }

    private static void M1007()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ShiftRightArithmeticVariable(In.V512i64(0), In.Count512u64(0)));
        hash = Hash.Add(hash, Avx512F.ShiftRightArithmeticVariable(In.V512i64(11), In.Count512u64(1)));
        Check.Result(1007, "Avx512F.ShiftRightArithmeticVariable(Vector512<long>, Vector512<ulong>)", hash);
    }

    private static void M1008()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.RotateLeft(In.V512i32(0), 3));
        hash = Hash.Add(hash, Avx512F.RotateLeft(In.V512i32(11), 5));
        Check.Result(1008, "Avx512F.RotateLeft(Vector512<int>, byte)", hash);
    }

    private static void M1009()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.RotateLeft(In.V512u32(0), 3));
        hash = Hash.Add(hash, Avx512F.RotateLeft(In.V512u32(11), 5));
        Check.Result(1009, "Avx512F.RotateLeft(Vector512<uint>, byte)", hash);
    }

    private static void M1010()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.RotateLeft(In.V512i64(0), 3));
        hash = Hash.Add(hash, Avx512F.RotateLeft(In.V512i64(11), 5));
        Check.Result(1010, "Avx512F.RotateLeft(Vector512<long>, byte)", hash);
    }

    private static void M1011()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.RotateLeft(In.V512u64(0), 3));
        hash = Hash.Add(hash, Avx512F.RotateLeft(In.V512u64(11), 5));
        Check.Result(1011, "Avx512F.RotateLeft(Vector512<ulong>, byte)", hash);
    }

    private static void M1012()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.RotateLeftVariable(In.V512i32(0), In.Count512u32(0)));
        hash = Hash.Add(hash, Avx512F.RotateLeftVariable(In.V512i32(11), In.Count512u32(1)));
        Check.Result(1012, "Avx512F.RotateLeftVariable(Vector512<int>, Vector512<uint>)", hash);
    }

    private static void M1013()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.RotateLeftVariable(In.V512u32(0), In.Count512u32(0)));
        hash = Hash.Add(hash, Avx512F.RotateLeftVariable(In.V512u32(11), In.Count512u32(1)));
        Check.Result(1013, "Avx512F.RotateLeftVariable(Vector512<uint>, Vector512<uint>)", hash);
    }

    private static void M1014()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.RotateLeftVariable(In.V512i64(0), In.Count512u64(0)));
        hash = Hash.Add(hash, Avx512F.RotateLeftVariable(In.V512i64(11), In.Count512u64(1)));
        Check.Result(1014, "Avx512F.RotateLeftVariable(Vector512<long>, Vector512<ulong>)", hash);
    }

    private static void M1015()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.RotateLeftVariable(In.V512u64(0), In.Count512u64(0)));
        hash = Hash.Add(hash, Avx512F.RotateLeftVariable(In.V512u64(11), In.Count512u64(1)));
        Check.Result(1015, "Avx512F.RotateLeftVariable(Vector512<ulong>, Vector512<ulong>)", hash);
    }

    private static void M1016()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.RotateRight(In.V512i32(0), 3));
        hash = Hash.Add(hash, Avx512F.RotateRight(In.V512i32(11), 5));
        Check.Result(1016, "Avx512F.RotateRight(Vector512<int>, byte)", hash);
    }

    private static void M1017()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.RotateRight(In.V512u32(0), 3));
        hash = Hash.Add(hash, Avx512F.RotateRight(In.V512u32(11), 5));
        Check.Result(1017, "Avx512F.RotateRight(Vector512<uint>, byte)", hash);
    }

    private static void M1018()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.RotateRight(In.V512i64(0), 3));
        hash = Hash.Add(hash, Avx512F.RotateRight(In.V512i64(11), 5));
        Check.Result(1018, "Avx512F.RotateRight(Vector512<long>, byte)", hash);
    }

    private static void M1019()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.RotateRight(In.V512u64(0), 3));
        hash = Hash.Add(hash, Avx512F.RotateRight(In.V512u64(11), 5));
        Check.Result(1019, "Avx512F.RotateRight(Vector512<ulong>, byte)", hash);
    }

    private static void M1020()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.RotateRightVariable(In.V512i32(0), In.Count512u32(0)));
        hash = Hash.Add(hash, Avx512F.RotateRightVariable(In.V512i32(11), In.Count512u32(1)));
        Check.Result(1020, "Avx512F.RotateRightVariable(Vector512<int>, Vector512<uint>)", hash);
    }

    private static void M1021()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.RotateRightVariable(In.V512u32(0), In.Count512u32(0)));
        hash = Hash.Add(hash, Avx512F.RotateRightVariable(In.V512u32(11), In.Count512u32(1)));
        Check.Result(1021, "Avx512F.RotateRightVariable(Vector512<uint>, Vector512<uint>)", hash);
    }

    private static void M1022()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.RotateRightVariable(In.V512i64(0), In.Count512u64(0)));
        hash = Hash.Add(hash, Avx512F.RotateRightVariable(In.V512i64(11), In.Count512u64(1)));
        Check.Result(1022, "Avx512F.RotateRightVariable(Vector512<long>, Vector512<ulong>)", hash);
    }

    private static void M1023()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.RotateRightVariable(In.V512u64(0), In.Count512u64(0)));
        hash = Hash.Add(hash, Avx512F.RotateRightVariable(In.V512u64(11), In.Count512u64(1)));
        Check.Result(1023, "Avx512F.RotateRightVariable(Vector512<ulong>, Vector512<ulong>)", hash);
    }

    private static void M1024()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Shuffle(In.V512i32(0), 178));
        hash = Hash.Add(hash, Avx512F.Shuffle(In.V512i32(11), 79));
        Check.Result(1024, "Avx512F.Shuffle(Vector512<int>, byte)", hash);
    }

    private static void M1025()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Shuffle(In.V512u32(0), 178));
        hash = Hash.Add(hash, Avx512F.Shuffle(In.V512u32(11), 79));
        Check.Result(1025, "Avx512F.Shuffle(Vector512<uint>, byte)", hash);
    }

    private static void M1026()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Shuffle4x128(In.V512i32(0), In.V512i32(7), 179));
        hash = Hash.Add(hash, Avx512F.Shuffle4x128(In.V512i32(11), In.V512i32(18), 80));
        Check.Result(1026, "Avx512F.Shuffle4x128(Vector512<int>, Vector512<int>, byte)", hash);
    }

    private static void M1027()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Shuffle4x128(In.V512u32(0), In.V512u32(7), 179));
        hash = Hash.Add(hash, Avx512F.Shuffle4x128(In.V512u32(11), In.V512u32(18), 80));
        Check.Result(1027, "Avx512F.Shuffle4x128(Vector512<uint>, Vector512<uint>, byte)", hash);
    }

    private static void M1028()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Shuffle4x128(In.V512i64(0), In.V512i64(7), 179));
        hash = Hash.Add(hash, Avx512F.Shuffle4x128(In.V512i64(11), In.V512i64(18), 80));
        Check.Result(1028, "Avx512F.Shuffle4x128(Vector512<long>, Vector512<long>, byte)", hash);
    }

    private static void M1029()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Shuffle4x128(In.V512u64(0), In.V512u64(7), 179));
        hash = Hash.Add(hash, Avx512F.Shuffle4x128(In.V512u64(11), In.V512u64(18), 80));
        Check.Result(1029, "Avx512F.Shuffle4x128(Vector512<ulong>, Vector512<ulong>, byte)", hash);
    }

    private static void M1030()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.TernaryLogic(In.V512i8(0), In.V512i8(7), In.V512i8(14), 180));
        hash = Hash.Add(hash, Avx512F.TernaryLogic(In.V512i8(11), In.V512i8(18), In.V512i8(25), 81));
        Check.Result(1030, "Avx512F.TernaryLogic(Vector512<sbyte>, Vector512<sbyte>, Vector512<sbyte>, byte)", hash);
    }

    private static void M1031()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.TernaryLogic(In.V512u8(0), In.V512u8(7), In.V512u8(14), 180));
        hash = Hash.Add(hash, Avx512F.TernaryLogic(In.V512u8(11), In.V512u8(18), In.V512u8(25), 81));
        Check.Result(1031, "Avx512F.TernaryLogic(Vector512<byte>, Vector512<byte>, Vector512<byte>, byte)", hash);
    }

    private static void M1032()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.TernaryLogic(In.V512i16(0), In.V512i16(7), In.V512i16(14), 180));
        hash = Hash.Add(hash, Avx512F.TernaryLogic(In.V512i16(11), In.V512i16(18), In.V512i16(25), 81));
        Check.Result(1032, "Avx512F.TernaryLogic(Vector512<short>, Vector512<short>, Vector512<short>, byte)", hash);
    }

    private static void M1033()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.TernaryLogic(In.V512u16(0), In.V512u16(7), In.V512u16(14), 180));
        hash = Hash.Add(hash, Avx512F.TernaryLogic(In.V512u16(11), In.V512u16(18), In.V512u16(25), 81));
        Check.Result(1033, "Avx512F.TernaryLogic(Vector512<ushort>, Vector512<ushort>, Vector512<ushort>, byte)", hash);
    }

    private static void M1034()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.TernaryLogic(In.V512i32(0), In.V512i32(7), In.V512i32(14), 180));
        hash = Hash.Add(hash, Avx512F.TernaryLogic(In.V512i32(11), In.V512i32(18), In.V512i32(25), 81));
        Check.Result(1034, "Avx512F.TernaryLogic(Vector512<int>, Vector512<int>, Vector512<int>, byte)", hash);
    }

    private static void M1035()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.TernaryLogic(In.V512u32(0), In.V512u32(7), In.V512u32(14), 180));
        hash = Hash.Add(hash, Avx512F.TernaryLogic(In.V512u32(11), In.V512u32(18), In.V512u32(25), 81));
        Check.Result(1035, "Avx512F.TernaryLogic(Vector512<uint>, Vector512<uint>, Vector512<uint>, byte)", hash);
    }

    private static void M1036()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.TernaryLogic(In.V512i64(0), In.V512i64(7), In.V512i64(14), 180));
        hash = Hash.Add(hash, Avx512F.TernaryLogic(In.V512i64(11), In.V512i64(18), In.V512i64(25), 81));
        Check.Result(1036, "Avx512F.TernaryLogic(Vector512<long>, Vector512<long>, Vector512<long>, byte)", hash);
    }

    private static void M1037()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.TernaryLogic(In.V512u64(0), In.V512u64(7), In.V512u64(14), 180));
        hash = Hash.Add(hash, Avx512F.TernaryLogic(In.V512u64(11), In.V512u64(18), In.V512u64(25), 81));
        Check.Result(1037, "Avx512F.TernaryLogic(Vector512<ulong>, Vector512<ulong>, Vector512<ulong>, byte)", hash);
    }

    private static void M1038()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.AlignRight32(In.V512i32(0), In.V512i32(7), 3));
        hash = Hash.Add(hash, Avx512F.AlignRight32(In.V512i32(11), In.V512i32(18), 5));
        Check.Result(1038, "Avx512F.AlignRight32(Vector512<int>, Vector512<int>, byte)", hash);
    }

    private static void M1039()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.AlignRight32(In.V512u32(0), In.V512u32(7), 3));
        hash = Hash.Add(hash, Avx512F.AlignRight32(In.V512u32(11), In.V512u32(18), 5));
        Check.Result(1039, "Avx512F.AlignRight32(Vector512<uint>, Vector512<uint>, byte)", hash);
    }

    private static void M1040()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.AlignRight64(In.V512i64(0), In.V512i64(7), 3));
        hash = Hash.Add(hash, Avx512F.AlignRight64(In.V512i64(11), In.V512i64(18), 5));
        Check.Result(1040, "Avx512F.AlignRight64(Vector512<long>, Vector512<long>, byte)", hash);
    }

    private static void M1041()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.AlignRight64(In.V512u64(0), In.V512u64(7), 3));
        hash = Hash.Add(hash, Avx512F.AlignRight64(In.V512u64(11), In.V512u64(18), 5));
        Check.Result(1041, "Avx512F.AlignRight64(Vector512<ulong>, Vector512<ulong>, byte)", hash);
    }

    private static void M1042()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.UnpackHigh(In.V512i32(0), In.V512i32(7)));
        hash = Hash.Add(hash, Avx512F.UnpackHigh(In.V512i32(11), In.V512i32(18)));
        Check.Result(1042, "Avx512F.UnpackHigh(Vector512<int>, Vector512<int>)", hash);
    }

    private static void M1043()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.UnpackHigh(In.V512u32(0), In.V512u32(7)));
        hash = Hash.Add(hash, Avx512F.UnpackHigh(In.V512u32(11), In.V512u32(18)));
        Check.Result(1043, "Avx512F.UnpackHigh(Vector512<uint>, Vector512<uint>)", hash);
    }

    private static void M1044()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.UnpackHigh(In.V512i64(0), In.V512i64(7)));
        hash = Hash.Add(hash, Avx512F.UnpackHigh(In.V512i64(11), In.V512i64(18)));
        Check.Result(1044, "Avx512F.UnpackHigh(Vector512<long>, Vector512<long>)", hash);
    }

    private static void M1045()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.UnpackHigh(In.V512u64(0), In.V512u64(7)));
        hash = Hash.Add(hash, Avx512F.UnpackHigh(In.V512u64(11), In.V512u64(18)));
        Check.Result(1045, "Avx512F.UnpackHigh(Vector512<ulong>, Vector512<ulong>)", hash);
    }

    private static void M1046()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.UnpackLow(In.V512i32(0), In.V512i32(7)));
        hash = Hash.Add(hash, Avx512F.UnpackLow(In.V512i32(11), In.V512i32(18)));
        Check.Result(1046, "Avx512F.UnpackLow(Vector512<int>, Vector512<int>)", hash);
    }

    private static void M1047()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.UnpackLow(In.V512u32(0), In.V512u32(7)));
        hash = Hash.Add(hash, Avx512F.UnpackLow(In.V512u32(11), In.V512u32(18)));
        Check.Result(1047, "Avx512F.UnpackLow(Vector512<uint>, Vector512<uint>)", hash);
    }

    private static void M1048()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.UnpackLow(In.V512i64(0), In.V512i64(7)));
        hash = Hash.Add(hash, Avx512F.UnpackLow(In.V512i64(11), In.V512i64(18)));
        Check.Result(1048, "Avx512F.UnpackLow(Vector512<long>, Vector512<long>)", hash);
    }

    private static void M1049()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.UnpackLow(In.V512u64(0), In.V512u64(7)));
        hash = Hash.Add(hash, Avx512F.UnpackLow(In.V512u64(11), In.V512u64(18)));
        Check.Result(1049, "Avx512F.UnpackLow(Vector512<ulong>, Vector512<ulong>)", hash);
    }

    private static void M1050()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.BroadcastScalarToVector512(In.V128i32(0)));
        hash = Hash.Add(hash, Avx512F.BroadcastScalarToVector512(In.V128i32(11)));
        Check.Result(1050, "Avx512F.BroadcastScalarToVector512(Vector128<int>)", hash);
    }

    private static void M1051()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.BroadcastScalarToVector512(In.V128u32(0)));
        hash = Hash.Add(hash, Avx512F.BroadcastScalarToVector512(In.V128u32(11)));
        Check.Result(1051, "Avx512F.BroadcastScalarToVector512(Vector128<uint>)", hash);
    }

    private static void M1052()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.BroadcastScalarToVector512(In.V128i64(0)));
        hash = Hash.Add(hash, Avx512F.BroadcastScalarToVector512(In.V128i64(11)));
        Check.Result(1052, "Avx512F.BroadcastScalarToVector512(Vector128<long>)", hash);
    }

    private static void M1053()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.BroadcastScalarToVector512(In.V128u64(0)));
        hash = Hash.Add(hash, Avx512F.BroadcastScalarToVector512(In.V128u64(11)));
        Check.Result(1053, "Avx512F.BroadcastScalarToVector512(Vector128<ulong>)", hash);
    }

    private static void M1054()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToVector512Single(In.V512i32(0)));
        hash = Hash.Add(hash, Avx512F.ConvertToVector512Single(In.V512i32(11)));
        Check.Result(1054, "Avx512F.ConvertToVector512Single(Vector512<int>)", hash);
    }

    private static void M1055()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToVector512Single(In.V512u32(0)));
        hash = Hash.Add(hash, Avx512F.ConvertToVector512Single(In.V512u32(11)));
        Check.Result(1055, "Avx512F.ConvertToVector512Single(Vector512<uint>)", hash);
    }

    private static void M1056()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToVector512Int32(In.V512f32(0)));
        hash = Hash.Add(hash, Avx512F.ConvertToVector512Int32(In.V512f32(11)));
        Check.Result(1056, "Avx512F.ConvertToVector512Int32(Vector512<float>)", hash);
    }

    private static void M1057()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToVector512Int32WithTruncation(In.V512f32(0)));
        hash = Hash.Add(hash, Avx512F.ConvertToVector512Int32WithTruncation(In.V512f32(11)));
        Check.Result(1057, "Avx512F.ConvertToVector512Int32WithTruncation(Vector512<float>)", hash);
    }

    private static void M1058()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToVector512UInt32(In.V512f32(0)));
        hash = Hash.Add(hash, Avx512F.ConvertToVector512UInt32(In.V512f32(11)));
        Check.Result(1058, "Avx512F.ConvertToVector512UInt32(Vector512<float>)", hash);
    }

    private static void M1059()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToVector512UInt32WithTruncation(In.V512f32(0)));
        hash = Hash.Add(hash, Avx512F.ConvertToVector512UInt32WithTruncation(In.V512f32(11)));
        Check.Result(1059, "Avx512F.ConvertToVector512UInt32WithTruncation(Vector512<float>)", hash);
    }

    private static void M1060()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToVector512Double(In.V256f32(0)));
        hash = Hash.Add(hash, Avx512F.ConvertToVector512Double(In.V256f32(11)));
        Check.Result(1060, "Avx512F.ConvertToVector512Double(Vector256<float>)", hash);
    }

    private static void M1061()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToVector512Double(In.V256i32(0)));
        hash = Hash.Add(hash, Avx512F.ConvertToVector512Double(In.V256i32(11)));
        Check.Result(1061, "Avx512F.ConvertToVector512Double(Vector256<int>)", hash);
    }

    private static void M1062()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToVector512Double(In.V256u32(0)));
        hash = Hash.Add(hash, Avx512F.ConvertToVector512Double(In.V256u32(11)));
        Check.Result(1062, "Avx512F.ConvertToVector512Double(Vector256<uint>)", hash);
    }

    private static void M1063()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToVector256Single(In.V512f64(0)));
        hash = Hash.Add(hash, Avx512F.ConvertToVector256Single(In.V512f64(11)));
        Check.Result(1063, "Avx512F.ConvertToVector256Single(Vector512<double>)", hash);
    }

    private static void M1064()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToVector256Int32(In.V512f64(0)));
        hash = Hash.Add(hash, Avx512F.ConvertToVector256Int32(In.V512f64(11)));
        Check.Result(1064, "Avx512F.ConvertToVector256Int32(Vector512<double>)", hash);
    }

    private static void M1065()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToVector256Int32WithTruncation(In.V512f64(0)));
        hash = Hash.Add(hash, Avx512F.ConvertToVector256Int32WithTruncation(In.V512f64(11)));
        Check.Result(1065, "Avx512F.ConvertToVector256Int32WithTruncation(Vector512<double>)", hash);
    }

    private static void M1066()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToVector256UInt32(In.V512f64(0)));
        hash = Hash.Add(hash, Avx512F.ConvertToVector256UInt32(In.V512f64(11)));
        Check.Result(1066, "Avx512F.ConvertToVector256UInt32(Vector512<double>)", hash);
    }

    private static void M1067()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToVector256UInt32WithTruncation(In.V512f64(0)));
        hash = Hash.Add(hash, Avx512F.ConvertToVector256UInt32WithTruncation(In.V512f64(11)));
        Check.Result(1067, "Avx512F.ConvertToVector256UInt32WithTruncation(Vector512<double>)", hash);
    }

    private static void M1068()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToVector512Int32(In.V128i8(0)));
        hash = Hash.Add(hash, Avx512F.ConvertToVector512Int32(In.V128i8(11)));
        Check.Result(1068, "Avx512F.ConvertToVector512Int32(Vector128<sbyte>)", hash);
    }

    private static void M1069()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToVector512Int32(In.V128u8(0)));
        hash = Hash.Add(hash, Avx512F.ConvertToVector512Int32(In.V128u8(11)));
        Check.Result(1069, "Avx512F.ConvertToVector512Int32(Vector128<byte>)", hash);
    }

    private static void M1070()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToVector512Int32(In.V256i16(0)));
        hash = Hash.Add(hash, Avx512F.ConvertToVector512Int32(In.V256i16(11)));
        Check.Result(1070, "Avx512F.ConvertToVector512Int32(Vector256<short>)", hash);
    }

    private static void M1071()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToVector512Int32(In.V256u16(0)));
        hash = Hash.Add(hash, Avx512F.ConvertToVector512Int32(In.V256u16(11)));
        Check.Result(1071, "Avx512F.ConvertToVector512Int32(Vector256<ushort>)", hash);
    }

    private static void M1072()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToVector512UInt32(In.V128i8(0)));
        hash = Hash.Add(hash, Avx512F.ConvertToVector512UInt32(In.V128i8(11)));
        Check.Result(1072, "Avx512F.ConvertToVector512UInt32(Vector128<sbyte>)", hash);
    }

    private static void M1073()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToVector512UInt32(In.V128u8(0)));
        hash = Hash.Add(hash, Avx512F.ConvertToVector512UInt32(In.V128u8(11)));
        Check.Result(1073, "Avx512F.ConvertToVector512UInt32(Vector128<byte>)", hash);
    }

    private static void M1074()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToVector512UInt32(In.V256i16(0)));
        hash = Hash.Add(hash, Avx512F.ConvertToVector512UInt32(In.V256i16(11)));
        Check.Result(1074, "Avx512F.ConvertToVector512UInt32(Vector256<short>)", hash);
    }

    private static void M1075()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToVector512UInt32(In.V256u16(0)));
        hash = Hash.Add(hash, Avx512F.ConvertToVector512UInt32(In.V256u16(11)));
        Check.Result(1075, "Avx512F.ConvertToVector512UInt32(Vector256<ushort>)", hash);
    }

    private static void M1076()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToVector512Int64(In.V128i8(0)));
        hash = Hash.Add(hash, Avx512F.ConvertToVector512Int64(In.V128i8(11)));
        Check.Result(1076, "Avx512F.ConvertToVector512Int64(Vector128<sbyte>)", hash);
    }

    private static void M1077()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToVector512Int64(In.V128u8(0)));
        hash = Hash.Add(hash, Avx512F.ConvertToVector512Int64(In.V128u8(11)));
        Check.Result(1077, "Avx512F.ConvertToVector512Int64(Vector128<byte>)", hash);
    }

    private static void M1078()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToVector512Int64(In.V128i16(0)));
        hash = Hash.Add(hash, Avx512F.ConvertToVector512Int64(In.V128i16(11)));
        Check.Result(1078, "Avx512F.ConvertToVector512Int64(Vector128<short>)", hash);
    }

    private static void M1079()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToVector512Int64(In.V128u16(0)));
        hash = Hash.Add(hash, Avx512F.ConvertToVector512Int64(In.V128u16(11)));
        Check.Result(1079, "Avx512F.ConvertToVector512Int64(Vector128<ushort>)", hash);
    }

    private static void M1080()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToVector512Int64(In.V256i32(0)));
        hash = Hash.Add(hash, Avx512F.ConvertToVector512Int64(In.V256i32(11)));
        Check.Result(1080, "Avx512F.ConvertToVector512Int64(Vector256<int>)", hash);
    }

    private static void M1081()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToVector512Int64(In.V256u32(0)));
        hash = Hash.Add(hash, Avx512F.ConvertToVector512Int64(In.V256u32(11)));
        Check.Result(1081, "Avx512F.ConvertToVector512Int64(Vector256<uint>)", hash);
    }

    private static void M1082()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToVector512UInt64(In.V128i8(0)));
        hash = Hash.Add(hash, Avx512F.ConvertToVector512UInt64(In.V128i8(11)));
        Check.Result(1082, "Avx512F.ConvertToVector512UInt64(Vector128<sbyte>)", hash);
    }

    private static void M1083()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToVector512UInt64(In.V128u8(0)));
        hash = Hash.Add(hash, Avx512F.ConvertToVector512UInt64(In.V128u8(11)));
        Check.Result(1083, "Avx512F.ConvertToVector512UInt64(Vector128<byte>)", hash);
    }

    private static void M1084()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToVector512UInt64(In.V128i16(0)));
        hash = Hash.Add(hash, Avx512F.ConvertToVector512UInt64(In.V128i16(11)));
        Check.Result(1084, "Avx512F.ConvertToVector512UInt64(Vector128<short>)", hash);
    }

    private static void M1085()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToVector512UInt64(In.V128u16(0)));
        hash = Hash.Add(hash, Avx512F.ConvertToVector512UInt64(In.V128u16(11)));
        Check.Result(1085, "Avx512F.ConvertToVector512UInt64(Vector128<ushort>)", hash);
    }

    private static void M1086()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToVector512UInt64(In.V256i32(0)));
        hash = Hash.Add(hash, Avx512F.ConvertToVector512UInt64(In.V256i32(11)));
        Check.Result(1086, "Avx512F.ConvertToVector512UInt64(Vector256<int>)", hash);
    }

    private static void M1087()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToVector512UInt64(In.V256u32(0)));
        hash = Hash.Add(hash, Avx512F.ConvertToVector512UInt64(In.V256u32(11)));
        Check.Result(1087, "Avx512F.ConvertToVector512UInt64(Vector256<uint>)", hash);
    }

    private static void M1088()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToVector256Int32(In.V512i64(0)));
        hash = Hash.Add(hash, Avx512F.ConvertToVector256Int32(In.V512i64(11)));
        Check.Result(1088, "Avx512F.ConvertToVector256Int32(Vector512<long>)", hash);
    }

    private static void M1089()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToVector256Int32(In.V512u64(0)));
        hash = Hash.Add(hash, Avx512F.ConvertToVector256Int32(In.V512u64(11)));
        Check.Result(1089, "Avx512F.ConvertToVector256Int32(Vector512<ulong>)", hash);
    }

    private static void M1090()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToVector256UInt32(In.V512i64(0)));
        hash = Hash.Add(hash, Avx512F.ConvertToVector256UInt32(In.V512i64(11)));
        Check.Result(1090, "Avx512F.ConvertToVector256UInt32(Vector512<long>)", hash);
    }

    private static void M1091()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToVector256UInt32(In.V512u64(0)));
        hash = Hash.Add(hash, Avx512F.ConvertToVector256UInt32(In.V512u64(11)));
        Check.Result(1091, "Avx512F.ConvertToVector256UInt32(Vector512<ulong>)", hash);
    }

    private static void M1092()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToVector256Int32WithSaturation(In.V512i64(0)));
        hash = Hash.Add(hash, Avx512F.ConvertToVector256Int32WithSaturation(In.V512i64(11)));
        Check.Result(1092, "Avx512F.ConvertToVector256Int32WithSaturation(Vector512<long>)", hash);
    }

    private static void M1093()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToVector256UInt32WithSaturation(In.V512u64(0)));
        hash = Hash.Add(hash, Avx512F.ConvertToVector256UInt32WithSaturation(In.V512u64(11)));
        Check.Result(1093, "Avx512F.ConvertToVector256UInt32WithSaturation(Vector512<ulong>)", hash);
    }

    private static void M1094()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToVector256Int16(In.V512i32(0)));
        hash = Hash.Add(hash, Avx512F.ConvertToVector256Int16(In.V512i32(11)));
        Check.Result(1094, "Avx512F.ConvertToVector256Int16(Vector512<int>)", hash);
    }

    private static void M1095()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToVector256Int16(In.V512u32(0)));
        hash = Hash.Add(hash, Avx512F.ConvertToVector256Int16(In.V512u32(11)));
        Check.Result(1095, "Avx512F.ConvertToVector256Int16(Vector512<uint>)", hash);
    }

    private static void M1096()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToVector256UInt16(In.V512i32(0)));
        hash = Hash.Add(hash, Avx512F.ConvertToVector256UInt16(In.V512i32(11)));
        Check.Result(1096, "Avx512F.ConvertToVector256UInt16(Vector512<int>)", hash);
    }

    private static void M1097()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToVector256UInt16(In.V512u32(0)));
        hash = Hash.Add(hash, Avx512F.ConvertToVector256UInt16(In.V512u32(11)));
        Check.Result(1097, "Avx512F.ConvertToVector256UInt16(Vector512<uint>)", hash);
    }

    private static void M1098()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToVector256Int16WithSaturation(In.V512i32(0)));
        hash = Hash.Add(hash, Avx512F.ConvertToVector256Int16WithSaturation(In.V512i32(11)));
        Check.Result(1098, "Avx512F.ConvertToVector256Int16WithSaturation(Vector512<int>)", hash);
    }

    private static void M1099()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToVector256UInt16WithSaturation(In.V512u32(0)));
        hash = Hash.Add(hash, Avx512F.ConvertToVector256UInt16WithSaturation(In.V512u32(11)));
        Check.Result(1099, "Avx512F.ConvertToVector256UInt16WithSaturation(Vector512<uint>)", hash);
    }

    private static void M1100()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToVector128Byte(In.V512i32(0)));
        hash = Hash.Add(hash, Avx512F.ConvertToVector128Byte(In.V512i32(11)));
        Check.Result(1100, "Avx512F.ConvertToVector128Byte(Vector512<int>)", hash);
    }

    private static void M1101()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToVector128Byte(In.V512u32(0)));
        hash = Hash.Add(hash, Avx512F.ConvertToVector128Byte(In.V512u32(11)));
        Check.Result(1101, "Avx512F.ConvertToVector128Byte(Vector512<uint>)", hash);
    }

    private static void M1102()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToVector128Byte(In.V512i64(0)));
        hash = Hash.Add(hash, Avx512F.ConvertToVector128Byte(In.V512i64(11)));
        Check.Result(1102, "Avx512F.ConvertToVector128Byte(Vector512<long>)", hash);
    }

    private static void M1103()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToVector128Byte(In.V512u64(0)));
        hash = Hash.Add(hash, Avx512F.ConvertToVector128Byte(In.V512u64(11)));
        Check.Result(1103, "Avx512F.ConvertToVector128Byte(Vector512<ulong>)", hash);
    }

    private static void M1104()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToVector128SByte(In.V512i32(0)));
        hash = Hash.Add(hash, Avx512F.ConvertToVector128SByte(In.V512i32(11)));
        Check.Result(1104, "Avx512F.ConvertToVector128SByte(Vector512<int>)", hash);
    }

    private static void M1105()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToVector128SByte(In.V512i64(0)));
        hash = Hash.Add(hash, Avx512F.ConvertToVector128SByte(In.V512i64(11)));
        Check.Result(1105, "Avx512F.ConvertToVector128SByte(Vector512<long>)", hash);
    }

    private static void M1106()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToVector128Int16(In.V512i64(0)));
        hash = Hash.Add(hash, Avx512F.ConvertToVector128Int16(In.V512i64(11)));
        Check.Result(1106, "Avx512F.ConvertToVector128Int16(Vector512<long>)", hash);
    }

    private static void M1107()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToVector128UInt16(In.V512u64(0)));
        hash = Hash.Add(hash, Avx512F.ConvertToVector128UInt16(In.V512u64(11)));
        Check.Result(1107, "Avx512F.ConvertToVector128UInt16(Vector512<ulong>)", hash);
    }

    private static void M1108()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToVector128ByteWithSaturation(In.V512u32(0)));
        hash = Hash.Add(hash, Avx512F.ConvertToVector128ByteWithSaturation(In.V512u32(11)));
        Check.Result(1108, "Avx512F.ConvertToVector128ByteWithSaturation(Vector512<uint>)", hash);
    }

    private static void M1109()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToVector128SByteWithSaturation(In.V512i32(0)));
        hash = Hash.Add(hash, Avx512F.ConvertToVector128SByteWithSaturation(In.V512i32(11)));
        Check.Result(1109, "Avx512F.ConvertToVector128SByteWithSaturation(Vector512<int>)", hash);
    }

    private static void M1110()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToVector128ByteWithSaturation(In.V512u64(0)));
        hash = Hash.Add(hash, Avx512F.ConvertToVector128ByteWithSaturation(In.V512u64(11)));
        Check.Result(1110, "Avx512F.ConvertToVector128ByteWithSaturation(Vector512<ulong>)", hash);
    }

    private static void M1111()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToVector128SByteWithSaturation(In.V512i64(0)));
        hash = Hash.Add(hash, Avx512F.ConvertToVector128SByteWithSaturation(In.V512i64(11)));
        Check.Result(1111, "Avx512F.ConvertToVector128SByteWithSaturation(Vector512<long>)", hash);
    }

    private static void M1112()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToVector128Int16WithSaturation(In.V512i64(0)));
        hash = Hash.Add(hash, Avx512F.ConvertToVector128Int16WithSaturation(In.V512i64(11)));
        Check.Result(1112, "Avx512F.ConvertToVector128Int16WithSaturation(Vector512<long>)", hash);
    }

    private static void M1113()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToVector128UInt16WithSaturation(In.V512u64(0)));
        hash = Hash.Add(hash, Avx512F.ConvertToVector128UInt16WithSaturation(In.V512u64(11)));
        Check.Result(1113, "Avx512F.ConvertToVector128UInt16WithSaturation(Vector512<ulong>)", hash);
    }

    private static void M1114()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ExtractVector256(In.V512i8(0), 1));
        hash = Hash.Add(hash, Avx512F.ExtractVector256(In.V512i8(11), 0));
        Check.Result(1114, "Avx512F.ExtractVector256(Vector512<sbyte>, byte)", hash);
    }

    private static void M1115()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.InsertVector256(In.V512i8(0), In.V256i8(7), 1));
        hash = Hash.Add(hash, Avx512F.InsertVector256(In.V512i8(11), In.V256i8(18), 0));
        Check.Result(1115, "Avx512F.InsertVector256(Vector512<sbyte>, Vector256<sbyte>, byte)", hash);
    }

    private static void M1116()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ExtractVector128(In.V512i8(0), 3));
        hash = Hash.Add(hash, Avx512F.ExtractVector128(In.V512i8(11), 1));
        Check.Result(1116, "Avx512F.ExtractVector128(Vector512<sbyte>, byte)", hash);
    }

    private static void M1117()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.InsertVector128(In.V512i8(0), In.V128i8(7), 3));
        hash = Hash.Add(hash, Avx512F.InsertVector128(In.V512i8(11), In.V128i8(18), 1));
        Check.Result(1117, "Avx512F.InsertVector128(Vector512<sbyte>, Vector128<sbyte>, byte)", hash);
    }

    private static void M1118()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ExtractVector256(In.V512u8(0), 1));
        hash = Hash.Add(hash, Avx512F.ExtractVector256(In.V512u8(11), 0));
        Check.Result(1118, "Avx512F.ExtractVector256(Vector512<byte>, byte)", hash);
    }

    private static void M1119()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.InsertVector256(In.V512u8(0), In.V256u8(7), 1));
        hash = Hash.Add(hash, Avx512F.InsertVector256(In.V512u8(11), In.V256u8(18), 0));
        Check.Result(1119, "Avx512F.InsertVector256(Vector512<byte>, Vector256<byte>, byte)", hash);
    }

    private static void M1120()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ExtractVector128(In.V512u8(0), 3));
        hash = Hash.Add(hash, Avx512F.ExtractVector128(In.V512u8(11), 1));
        Check.Result(1120, "Avx512F.ExtractVector128(Vector512<byte>, byte)", hash);
    }

    private static void M1121()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.InsertVector128(In.V512u8(0), In.V128u8(7), 3));
        hash = Hash.Add(hash, Avx512F.InsertVector128(In.V512u8(11), In.V128u8(18), 1));
        Check.Result(1121, "Avx512F.InsertVector128(Vector512<byte>, Vector128<byte>, byte)", hash);
    }

    private static void M1122()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ExtractVector256(In.V512i16(0), 1));
        hash = Hash.Add(hash, Avx512F.ExtractVector256(In.V512i16(11), 0));
        Check.Result(1122, "Avx512F.ExtractVector256(Vector512<short>, byte)", hash);
    }

    private static void M1123()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.InsertVector256(In.V512i16(0), In.V256i16(7), 1));
        hash = Hash.Add(hash, Avx512F.InsertVector256(In.V512i16(11), In.V256i16(18), 0));
        Check.Result(1123, "Avx512F.InsertVector256(Vector512<short>, Vector256<short>, byte)", hash);
    }

    private static void M1124()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ExtractVector128(In.V512i16(0), 3));
        hash = Hash.Add(hash, Avx512F.ExtractVector128(In.V512i16(11), 1));
        Check.Result(1124, "Avx512F.ExtractVector128(Vector512<short>, byte)", hash);
    }

    private static void M1125()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.InsertVector128(In.V512i16(0), In.V128i16(7), 3));
        hash = Hash.Add(hash, Avx512F.InsertVector128(In.V512i16(11), In.V128i16(18), 1));
        Check.Result(1125, "Avx512F.InsertVector128(Vector512<short>, Vector128<short>, byte)", hash);
    }

    private static void M1126()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ExtractVector256(In.V512u16(0), 1));
        hash = Hash.Add(hash, Avx512F.ExtractVector256(In.V512u16(11), 0));
        Check.Result(1126, "Avx512F.ExtractVector256(Vector512<ushort>, byte)", hash);
    }

    private static void M1127()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.InsertVector256(In.V512u16(0), In.V256u16(7), 1));
        hash = Hash.Add(hash, Avx512F.InsertVector256(In.V512u16(11), In.V256u16(18), 0));
        Check.Result(1127, "Avx512F.InsertVector256(Vector512<ushort>, Vector256<ushort>, byte)", hash);
    }

    private static void M1128()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ExtractVector128(In.V512u16(0), 3));
        hash = Hash.Add(hash, Avx512F.ExtractVector128(In.V512u16(11), 1));
        Check.Result(1128, "Avx512F.ExtractVector128(Vector512<ushort>, byte)", hash);
    }

    private static void M1129()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.InsertVector128(In.V512u16(0), In.V128u16(7), 3));
        hash = Hash.Add(hash, Avx512F.InsertVector128(In.V512u16(11), In.V128u16(18), 1));
        Check.Result(1129, "Avx512F.InsertVector128(Vector512<ushort>, Vector128<ushort>, byte)", hash);
    }

    private static void M1130()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ExtractVector256(In.V512i32(0), 1));
        hash = Hash.Add(hash, Avx512F.ExtractVector256(In.V512i32(11), 0));
        Check.Result(1130, "Avx512F.ExtractVector256(Vector512<int>, byte)", hash);
    }

    private static void M1131()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.InsertVector256(In.V512i32(0), In.V256i32(7), 1));
        hash = Hash.Add(hash, Avx512F.InsertVector256(In.V512i32(11), In.V256i32(18), 0));
        Check.Result(1131, "Avx512F.InsertVector256(Vector512<int>, Vector256<int>, byte)", hash);
    }

    private static void M1132()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ExtractVector128(In.V512i32(0), 3));
        hash = Hash.Add(hash, Avx512F.ExtractVector128(In.V512i32(11), 1));
        Check.Result(1132, "Avx512F.ExtractVector128(Vector512<int>, byte)", hash);
    }

    private static void M1133()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.InsertVector128(In.V512i32(0), In.V128i32(7), 3));
        hash = Hash.Add(hash, Avx512F.InsertVector128(In.V512i32(11), In.V128i32(18), 1));
        Check.Result(1133, "Avx512F.InsertVector128(Vector512<int>, Vector128<int>, byte)", hash);
    }

    private static void M1134()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ExtractVector256(In.V512u32(0), 1));
        hash = Hash.Add(hash, Avx512F.ExtractVector256(In.V512u32(11), 0));
        Check.Result(1134, "Avx512F.ExtractVector256(Vector512<uint>, byte)", hash);
    }

    private static void M1135()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.InsertVector256(In.V512u32(0), In.V256u32(7), 1));
        hash = Hash.Add(hash, Avx512F.InsertVector256(In.V512u32(11), In.V256u32(18), 0));
        Check.Result(1135, "Avx512F.InsertVector256(Vector512<uint>, Vector256<uint>, byte)", hash);
    }

    private static void M1136()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ExtractVector128(In.V512u32(0), 3));
        hash = Hash.Add(hash, Avx512F.ExtractVector128(In.V512u32(11), 1));
        Check.Result(1136, "Avx512F.ExtractVector128(Vector512<uint>, byte)", hash);
    }

    private static void M1137()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.InsertVector128(In.V512u32(0), In.V128u32(7), 3));
        hash = Hash.Add(hash, Avx512F.InsertVector128(In.V512u32(11), In.V128u32(18), 1));
        Check.Result(1137, "Avx512F.InsertVector128(Vector512<uint>, Vector128<uint>, byte)", hash);
    }

    private static void M1138()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ExtractVector256(In.V512i64(0), 1));
        hash = Hash.Add(hash, Avx512F.ExtractVector256(In.V512i64(11), 0));
        Check.Result(1138, "Avx512F.ExtractVector256(Vector512<long>, byte)", hash);
    }

    private static void M1139()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.InsertVector256(In.V512i64(0), In.V256i64(7), 1));
        hash = Hash.Add(hash, Avx512F.InsertVector256(In.V512i64(11), In.V256i64(18), 0));
        Check.Result(1139, "Avx512F.InsertVector256(Vector512<long>, Vector256<long>, byte)", hash);
    }

    private static void M1140()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ExtractVector128(In.V512i64(0), 3));
        hash = Hash.Add(hash, Avx512F.ExtractVector128(In.V512i64(11), 1));
        Check.Result(1140, "Avx512F.ExtractVector128(Vector512<long>, byte)", hash);
    }

    private static void M1141()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.InsertVector128(In.V512i64(0), In.V128i64(7), 3));
        hash = Hash.Add(hash, Avx512F.InsertVector128(In.V512i64(11), In.V128i64(18), 1));
        Check.Result(1141, "Avx512F.InsertVector128(Vector512<long>, Vector128<long>, byte)", hash);
    }

    private static void M1142()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ExtractVector256(In.V512u64(0), 1));
        hash = Hash.Add(hash, Avx512F.ExtractVector256(In.V512u64(11), 0));
        Check.Result(1142, "Avx512F.ExtractVector256(Vector512<ulong>, byte)", hash);
    }

    private static void M1143()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.InsertVector256(In.V512u64(0), In.V256u64(7), 1));
        hash = Hash.Add(hash, Avx512F.InsertVector256(In.V512u64(11), In.V256u64(18), 0));
        Check.Result(1143, "Avx512F.InsertVector256(Vector512<ulong>, Vector256<ulong>, byte)", hash);
    }

    private static void M1144()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ExtractVector128(In.V512u64(0), 3));
        hash = Hash.Add(hash, Avx512F.ExtractVector128(In.V512u64(11), 1));
        Check.Result(1144, "Avx512F.ExtractVector128(Vector512<ulong>, byte)", hash);
    }

    private static void M1145()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.InsertVector128(In.V512u64(0), In.V128u64(7), 3));
        hash = Hash.Add(hash, Avx512F.InsertVector128(In.V512u64(11), In.V128u64(18), 1));
        Check.Result(1145, "Avx512F.InsertVector128(Vector512<ulong>, Vector128<ulong>, byte)", hash);
    }

    private static void M1146()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ExtractVector256(In.V512f64(0), 1));
        hash = Hash.Add(hash, Avx512F.ExtractVector256(In.V512f64(11), 0));
        Check.Result(1146, "Avx512F.ExtractVector256(Vector512<double>, byte)", hash);
    }

    private static void M1147()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.InsertVector256(In.V512f64(0), In.V256f64(7), 1));
        hash = Hash.Add(hash, Avx512F.InsertVector256(In.V512f64(11), In.V256f64(18), 0));
        Check.Result(1147, "Avx512F.InsertVector256(Vector512<double>, Vector256<double>, byte)", hash);
    }

    private static void M1148()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ExtractVector128(In.V512f32(0), 3));
        hash = Hash.Add(hash, Avx512F.ExtractVector128(In.V512f32(11), 1));
        Check.Result(1148, "Avx512F.ExtractVector128(Vector512<float>, byte)", hash);
    }

    private static void M1149()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.InsertVector128(In.V512f32(0), In.V128f32(7), 3));
        hash = Hash.Add(hash, Avx512F.InsertVector128(In.V512f32(11), In.V128f32(18), 1));
        Check.Result(1149, "Avx512F.InsertVector128(Vector512<float>, Vector128<float>, byte)", hash);
    }

    private static void M1150()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ExtractVector256(In.V512f32(0), 1));
        hash = Hash.Add(hash, Avx512F.ExtractVector256(In.V512f32(11), 0));
        Check.Result(1150, "Avx512F.ExtractVector256(Vector512<float>, byte)", hash);
    }

    private static void M1151()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.InsertVector256(In.V512f32(0), In.V256f32(7), 1));
        hash = Hash.Add(hash, Avx512F.InsertVector256(In.V512f32(11), In.V256f32(18), 0));
        Check.Result(1151, "Avx512F.InsertVector256(Vector512<float>, Vector256<float>, byte)", hash);
    }

    private static void M1152()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ExtractVector128(In.V512f64(0), 3));
        hash = Hash.Add(hash, Avx512F.ExtractVector128(In.V512f64(11), 1));
        Check.Result(1152, "Avx512F.ExtractVector128(Vector512<double>, byte)", hash);
    }

    private static void M1153()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.InsertVector128(In.V512f64(0), In.V128f64(7), 3));
        hash = Hash.Add(hash, Avx512F.InsertVector128(In.V512f64(11), In.V128f64(18), 1));
        Check.Result(1153, "Avx512F.InsertVector128(Vector512<double>, Vector128<double>, byte)", hash);
    }

    private static void M1154()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToUInt32(In.V128f32(0)));
        hash = Hash.Add(hash, Avx512F.ConvertToUInt32(In.V128f32(11)));
        Check.Result(1154, "Avx512F.ConvertToUInt32(Vector128<float>)", hash);
    }

    private static void M1155()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToUInt32(In.V128f64(0)));
        hash = Hash.Add(hash, Avx512F.ConvertToUInt32(In.V128f64(11)));
        Check.Result(1155, "Avx512F.ConvertToUInt32(Vector128<double>)", hash);
    }

    private static void M1156()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToUInt32WithTruncation(In.V128f32(0)));
        hash = Hash.Add(hash, Avx512F.ConvertToUInt32WithTruncation(In.V128f32(11)));
        Check.Result(1156, "Avx512F.ConvertToUInt32WithTruncation(Vector128<float>)", hash);
    }

    private static void M1157()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToUInt32WithTruncation(In.V128f64(0)));
        hash = Hash.Add(hash, Avx512F.ConvertToUInt32WithTruncation(In.V128f64(11)));
        Check.Result(1157, "Avx512F.ConvertToUInt32WithTruncation(Vector128<double>)", hash);
    }

    private static void M1158()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertScalarToVector128Single(In.V128f32(0), Data.U32[10]));
        hash = Hash.Add(hash, Avx512F.ConvertScalarToVector128Single(In.V128f32(11), Data.U32[21]));
        Check.Result(1158, "Avx512F.ConvertScalarToVector128Single(Vector128<float>, uint)", hash);
    }

    private static void M1159()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertScalarToVector128Double(In.V128f64(0), Data.U32[10]));
        hash = Hash.Add(hash, Avx512F.ConvertScalarToVector128Double(In.V128f64(11), Data.U32[21]));
        Check.Result(1159, "Avx512F.ConvertScalarToVector128Double(Vector128<double>, uint)", hash);
    }

    private static void M1160()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Compress(In.V512f64(0), In.V512f64(7), In.V512f64(14)));
        hash = Hash.Add(hash, Avx512F.Compress(In.V512f64(11), In.V512f64(18), In.V512f64(25)));
        Check.Result(1160, "Avx512F.Compress(Vector512<double>, Vector512<double>, Vector512<double>)", hash);
    }

    private static void M1161()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Compress(In.V512i32(0), In.V512i32(7), In.V512i32(14)));
        hash = Hash.Add(hash, Avx512F.Compress(In.V512i32(11), In.V512i32(18), In.V512i32(25)));
        Check.Result(1161, "Avx512F.Compress(Vector512<int>, Vector512<int>, Vector512<int>)", hash);
    }

    private static void M1162()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Compress(In.V512i64(0), In.V512i64(7), In.V512i64(14)));
        hash = Hash.Add(hash, Avx512F.Compress(In.V512i64(11), In.V512i64(18), In.V512i64(25)));
        Check.Result(1162, "Avx512F.Compress(Vector512<long>, Vector512<long>, Vector512<long>)", hash);
    }

    private static void M1163()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Compress(In.V512f32(0), In.V512f32(7), In.V512f32(14)));
        hash = Hash.Add(hash, Avx512F.Compress(In.V512f32(11), In.V512f32(18), In.V512f32(25)));
        Check.Result(1163, "Avx512F.Compress(Vector512<float>, Vector512<float>, Vector512<float>)", hash);
    }

    private static void M1164()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Compress(In.V512u32(0), In.V512u32(7), In.V512u32(14)));
        hash = Hash.Add(hash, Avx512F.Compress(In.V512u32(11), In.V512u32(18), In.V512u32(25)));
        Check.Result(1164, "Avx512F.Compress(Vector512<uint>, Vector512<uint>, Vector512<uint>)", hash);
    }

    private static void M1165()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Compress(In.V512u64(0), In.V512u64(7), In.V512u64(14)));
        hash = Hash.Add(hash, Avx512F.Compress(In.V512u64(11), In.V512u64(18), In.V512u64(25)));
        Check.Result(1165, "Avx512F.Compress(Vector512<ulong>, Vector512<ulong>, Vector512<ulong>)", hash);
    }

    private static void M1166()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Expand(In.V512f64(0), In.V512f64(7), In.V512f64(14)));
        hash = Hash.Add(hash, Avx512F.Expand(In.V512f64(11), In.V512f64(18), In.V512f64(25)));
        Check.Result(1166, "Avx512F.Expand(Vector512<double>, Vector512<double>, Vector512<double>)", hash);
    }

    private static void M1167()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Expand(In.V512i32(0), In.V512i32(7), In.V512i32(14)));
        hash = Hash.Add(hash, Avx512F.Expand(In.V512i32(11), In.V512i32(18), In.V512i32(25)));
        Check.Result(1167, "Avx512F.Expand(Vector512<int>, Vector512<int>, Vector512<int>)", hash);
    }

    private static void M1168()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Expand(In.V512i64(0), In.V512i64(7), In.V512i64(14)));
        hash = Hash.Add(hash, Avx512F.Expand(In.V512i64(11), In.V512i64(18), In.V512i64(25)));
        Check.Result(1168, "Avx512F.Expand(Vector512<long>, Vector512<long>, Vector512<long>)", hash);
    }

    private static void M1169()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Expand(In.V512f32(0), In.V512f32(7), In.V512f32(14)));
        hash = Hash.Add(hash, Avx512F.Expand(In.V512f32(11), In.V512f32(18), In.V512f32(25)));
        Check.Result(1169, "Avx512F.Expand(Vector512<float>, Vector512<float>, Vector512<float>)", hash);
    }

    private static void M1170()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Expand(In.V512u32(0), In.V512u32(7), In.V512u32(14)));
        hash = Hash.Add(hash, Avx512F.Expand(In.V512u32(11), In.V512u32(18), In.V512u32(25)));
        Check.Result(1170, "Avx512F.Expand(Vector512<uint>, Vector512<uint>, Vector512<uint>)", hash);
    }

    private static void M1171()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Expand(In.V512u64(0), In.V512u64(7), In.V512u64(14)));
        hash = Hash.Add(hash, Avx512F.Expand(In.V512u64(11), In.V512u64(18), In.V512u64(25)));
        Check.Result(1171, "Avx512F.Expand(Vector512<ulong>, Vector512<ulong>, Vector512<ulong>)", hash);
    }

    private static void M1172()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.MoveMask(In.V128u8(0)));
        hash = Hash.Add(hash, Avx512F.MoveMask(In.V128u8(11)));
        Check.Result(1172, "Avx512F.MoveMask(Vector128<byte>)", hash);
    }

    private static void M1173()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.MoveMask(In.V128i8(0)));
        hash = Hash.Add(hash, Avx512F.MoveMask(In.V128i8(11)));
        Check.Result(1173, "Avx512F.MoveMask(Vector128<sbyte>)", hash);
    }

    private static void M1174()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.MoveMask(In.V256i16(0)));
        hash = Hash.Add(hash, Avx512F.MoveMask(In.V256i16(11)));
        Check.Result(1174, "Avx512F.MoveMask(Vector256<short>)", hash);
    }

    private static void M1175()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.MoveMask(In.V256u16(0)));
        hash = Hash.Add(hash, Avx512F.MoveMask(In.V256u16(11)));
        Check.Result(1175, "Avx512F.MoveMask(Vector256<ushort>)", hash);
    }

    private static void M1176()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.MoveMask(In.V512i32(0)));
        hash = Hash.Add(hash, Avx512F.MoveMask(In.V512i32(11)));
        Check.Result(1176, "Avx512F.MoveMask(Vector512<int>)", hash);
    }

    private static void M1177()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.MoveMask(In.V512f32(0)));
        hash = Hash.Add(hash, Avx512F.MoveMask(In.V512f32(11)));
        Check.Result(1177, "Avx512F.MoveMask(Vector512<float>)", hash);
    }

    private static void M1178()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.MoveMask(In.V512u32(0)));
        hash = Hash.Add(hash, Avx512F.MoveMask(In.V512u32(11)));
        Check.Result(1178, "Avx512F.MoveMask(Vector512<uint>)", hash);
    }

    private static void M1179()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Fixup(In.V512f64(0), In.V512f64(7), In.V512i64(14), 180));
        hash = Hash.Add(hash, Avx512F.Fixup(In.V512f64(11), In.V512f64(18), In.V512i64(25), 81));
        Check.Result(1179, "Avx512F.Fixup(Vector512<double>, Vector512<double>, Vector512<long>, byte)", hash);
    }

    private static void M1180()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Fixup(In.V512f32(0), In.V512f32(7), In.V512i32(14), 180));
        hash = Hash.Add(hash, Avx512F.Fixup(In.V512f32(11), In.V512f32(18), In.V512i32(25), 81));
        Check.Result(1180, "Avx512F.Fixup(Vector512<float>, Vector512<float>, Vector512<int>, byte)", hash);
    }

    private static void M1181()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.GetMantissa(In.V512f64(0), 10));
        hash = Hash.Add(hash, Avx512F.GetMantissa(In.V512f64(11), 1));
        Check.Result(1181, "Avx512F.GetMantissa(Vector512<double>, byte)", hash);
    }

    private static void M1182()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.GetMantissa(In.V512f32(0), 10));
        hash = Hash.Add(hash, Avx512F.GetMantissa(In.V512f32(11), 1));
        Check.Result(1182, "Avx512F.GetMantissa(Vector512<float>, byte)", hash);
    }

    private static void M1183()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.TernaryLogic(In.V512f64(0), In.V512f64(7), In.V512f64(14), 180));
        hash = Hash.Add(hash, Avx512F.TernaryLogic(In.V512f64(11), In.V512f64(18), In.V512f64(25), 81));
        Check.Result(1183, "Avx512F.TernaryLogic(Vector512<double>, Vector512<double>, Vector512<double>, byte)", hash);
    }

    private static void M1184()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.TernaryLogic(In.V512f32(0), In.V512f32(7), In.V512f32(14), 180));
        hash = Hash.Add(hash, Avx512F.TernaryLogic(In.V512f32(11), In.V512f32(18), In.V512f32(25), 81));
        Check.Result(1184, "Avx512F.TernaryLogic(Vector512<float>, Vector512<float>, Vector512<float>, byte)", hash);
    }

    private static void M1185()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Add(In.V512f64(0), In.V512f64(7), FloatRoundingMode.ToEven));
        hash = Hash.Add(hash, Avx512F.Add(In.V512f64(11), In.V512f64(18), FloatRoundingMode.ToZero));
        Check.Result(1185, "Avx512F.Add(Vector512<double>, Vector512<double>, FloatRoundingMode)", hash);
    }

    private static void M1186()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Add(In.V512f32(0), In.V512f32(7), FloatRoundingMode.ToEven));
        hash = Hash.Add(hash, Avx512F.Add(In.V512f32(11), In.V512f32(18), FloatRoundingMode.ToZero));
        Check.Result(1186, "Avx512F.Add(Vector512<float>, Vector512<float>, FloatRoundingMode)", hash);
    }

    private static void M1187()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.AddScalar(In.V128f64(0), In.V128f64(7), FloatRoundingMode.ToEven));
        hash = Hash.Add(hash, Avx512F.AddScalar(In.V128f64(11), In.V128f64(18), FloatRoundingMode.ToZero));
        Check.Result(1187, "Avx512F.AddScalar(Vector128<double>, Vector128<double>, FloatRoundingMode)", hash);
    }

    private static void M1188()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.AddScalar(In.V128f32(0), In.V128f32(7), FloatRoundingMode.ToEven));
        hash = Hash.Add(hash, Avx512F.AddScalar(In.V128f32(11), In.V128f32(18), FloatRoundingMode.ToZero));
        Check.Result(1188, "Avx512F.AddScalar(Vector128<float>, Vector128<float>, FloatRoundingMode)", hash);
    }

    private static void M1189()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertScalarToVector128Single(In.V128f32(0), Data.I32[10], FloatRoundingMode.ToEven));
        hash = Hash.Add(hash, Avx512F.ConvertScalarToVector128Single(In.V128f32(11), Data.I32[21], FloatRoundingMode.ToZero));
        Check.Result(1189, "Avx512F.ConvertScalarToVector128Single(Vector128<float>, int, FloatRoundingMode)", hash);
    }

    private static void M1190()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertScalarToVector128Single(In.V128f32(0), In.V128f64(7), FloatRoundingMode.ToEven));
        hash = Hash.Add(hash, Avx512F.ConvertScalarToVector128Single(In.V128f32(11), In.V128f64(18), FloatRoundingMode.ToZero));
        Check.Result(1190, "Avx512F.ConvertScalarToVector128Single(Vector128<float>, Vector128<double>, FloatRoundingMode)", hash);
    }

    private static void M1191()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertScalarToVector128Single(In.V128f32(0), Data.U32[10], FloatRoundingMode.ToEven));
        hash = Hash.Add(hash, Avx512F.ConvertScalarToVector128Single(In.V128f32(11), Data.U32[21], FloatRoundingMode.ToZero));
        Check.Result(1191, "Avx512F.ConvertScalarToVector128Single(Vector128<float>, uint, FloatRoundingMode)", hash);
    }

    private static void M1192()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToInt32(In.V128f64(0), FloatRoundingMode.ToEven));
        hash = Hash.Add(hash, Avx512F.ConvertToInt32(In.V128f64(11), FloatRoundingMode.ToZero));
        Check.Result(1192, "Avx512F.ConvertToInt32(Vector128<double>, FloatRoundingMode)", hash);
    }

    private static void M1193()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToInt32(In.V128f32(0), FloatRoundingMode.ToEven));
        hash = Hash.Add(hash, Avx512F.ConvertToInt32(In.V128f32(11), FloatRoundingMode.ToZero));
        Check.Result(1193, "Avx512F.ConvertToInt32(Vector128<float>, FloatRoundingMode)", hash);
    }

    private static void M1194()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToUInt32(In.V128f64(0), FloatRoundingMode.ToEven));
        hash = Hash.Add(hash, Avx512F.ConvertToUInt32(In.V128f64(11), FloatRoundingMode.ToZero));
        Check.Result(1194, "Avx512F.ConvertToUInt32(Vector128<double>, FloatRoundingMode)", hash);
    }

    private static void M1195()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToUInt32(In.V128f32(0), FloatRoundingMode.ToEven));
        hash = Hash.Add(hash, Avx512F.ConvertToUInt32(In.V128f32(11), FloatRoundingMode.ToZero));
        Check.Result(1195, "Avx512F.ConvertToUInt32(Vector128<float>, FloatRoundingMode)", hash);
    }

    private static void M1196()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToVector128Int16(In.V512u64(0)));
        hash = Hash.Add(hash, Avx512F.ConvertToVector128Int16(In.V512u64(11)));
        Check.Result(1196, "Avx512F.ConvertToVector128Int16(Vector512<ulong>)", hash);
    }

    private static void M1197()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToVector128SByte(In.V512u32(0)));
        hash = Hash.Add(hash, Avx512F.ConvertToVector128SByte(In.V512u32(11)));
        Check.Result(1197, "Avx512F.ConvertToVector128SByte(Vector512<uint>)", hash);
    }

    private static void M1198()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToVector128SByte(In.V512u64(0)));
        hash = Hash.Add(hash, Avx512F.ConvertToVector128SByte(In.V512u64(11)));
        Check.Result(1198, "Avx512F.ConvertToVector128SByte(Vector512<ulong>)", hash);
    }

    private static void M1199()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToVector128UInt16(In.V512i64(0)));
        hash = Hash.Add(hash, Avx512F.ConvertToVector128UInt16(In.V512i64(11)));
        Check.Result(1199, "Avx512F.ConvertToVector128UInt16(Vector512<long>)", hash);
    }

    private static void M1200()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToVector256Int32(In.V512f64(0), FloatRoundingMode.ToEven));
        hash = Hash.Add(hash, Avx512F.ConvertToVector256Int32(In.V512f64(11), FloatRoundingMode.ToZero));
        Check.Result(1200, "Avx512F.ConvertToVector256Int32(Vector512<double>, FloatRoundingMode)", hash);
    }

    private static void M1201()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToVector256Single(In.V512f64(0), FloatRoundingMode.ToEven));
        hash = Hash.Add(hash, Avx512F.ConvertToVector256Single(In.V512f64(11), FloatRoundingMode.ToZero));
        Check.Result(1201, "Avx512F.ConvertToVector256Single(Vector512<double>, FloatRoundingMode)", hash);
    }

    private static void M1202()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToVector256UInt32(In.V512f64(0), FloatRoundingMode.ToEven));
        hash = Hash.Add(hash, Avx512F.ConvertToVector256UInt32(In.V512f64(11), FloatRoundingMode.ToZero));
        Check.Result(1202, "Avx512F.ConvertToVector256UInt32(Vector512<double>, FloatRoundingMode)", hash);
    }

    private static void M1203()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToVector512Int32(In.V512f32(0), FloatRoundingMode.ToEven));
        hash = Hash.Add(hash, Avx512F.ConvertToVector512Int32(In.V512f32(11), FloatRoundingMode.ToZero));
        Check.Result(1203, "Avx512F.ConvertToVector512Int32(Vector512<float>, FloatRoundingMode)", hash);
    }

    private static void M1204()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToVector512Single(In.V512i32(0), FloatRoundingMode.ToEven));
        hash = Hash.Add(hash, Avx512F.ConvertToVector512Single(In.V512i32(11), FloatRoundingMode.ToZero));
        Check.Result(1204, "Avx512F.ConvertToVector512Single(Vector512<int>, FloatRoundingMode)", hash);
    }

    private static void M1205()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToVector512Single(In.V512u32(0), FloatRoundingMode.ToEven));
        hash = Hash.Add(hash, Avx512F.ConvertToVector512Single(In.V512u32(11), FloatRoundingMode.ToZero));
        Check.Result(1205, "Avx512F.ConvertToVector512Single(Vector512<uint>, FloatRoundingMode)", hash);
    }

    private static void M1206()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ConvertToVector512UInt32(In.V512f32(0), FloatRoundingMode.ToEven));
        hash = Hash.Add(hash, Avx512F.ConvertToVector512UInt32(In.V512f32(11), FloatRoundingMode.ToZero));
        Check.Result(1206, "Avx512F.ConvertToVector512UInt32(Vector512<float>, FloatRoundingMode)", hash);
    }

    private static void M1207()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Divide(In.V512f64(0), In.V512f64(7), FloatRoundingMode.ToEven));
        hash = Hash.Add(hash, Avx512F.Divide(In.V512f64(11), In.V512f64(18), FloatRoundingMode.ToZero));
        Check.Result(1207, "Avx512F.Divide(Vector512<double>, Vector512<double>, FloatRoundingMode)", hash);
    }

    private static void M1208()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Divide(In.V512f32(0), In.V512f32(7), FloatRoundingMode.ToEven));
        hash = Hash.Add(hash, Avx512F.Divide(In.V512f32(11), In.V512f32(18), FloatRoundingMode.ToZero));
        Check.Result(1208, "Avx512F.Divide(Vector512<float>, Vector512<float>, FloatRoundingMode)", hash);
    }

    private static void M1209()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.DivideScalar(In.V128f64(0), In.V128f64(7), FloatRoundingMode.ToEven));
        hash = Hash.Add(hash, Avx512F.DivideScalar(In.V128f64(11), In.V128f64(18), FloatRoundingMode.ToZero));
        Check.Result(1209, "Avx512F.DivideScalar(Vector128<double>, Vector128<double>, FloatRoundingMode)", hash);
    }

    private static void M1210()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.DivideScalar(In.V128f32(0), In.V128f32(7), FloatRoundingMode.ToEven));
        hash = Hash.Add(hash, Avx512F.DivideScalar(In.V128f32(11), In.V128f32(18), FloatRoundingMode.ToZero));
        Check.Result(1210, "Avx512F.DivideScalar(Vector128<float>, Vector128<float>, FloatRoundingMode)", hash);
    }

    private static void M1211()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.FixupScalar(In.V128f64(0), In.V128f64(7), In.V128i64(14), 180));
        hash = Hash.Add(hash, Avx512F.FixupScalar(In.V128f64(11), In.V128f64(18), In.V128i64(25), 81));
        Check.Result(1211, "Avx512F.FixupScalar(Vector128<double>, Vector128<double>, Vector128<long>, byte)", hash);
    }

    private static void M1212()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.FixupScalar(In.V128f32(0), In.V128f32(7), In.V128i32(14), 180));
        hash = Hash.Add(hash, Avx512F.FixupScalar(In.V128f32(11), In.V128f32(18), In.V128i32(25), 81));
        Check.Result(1212, "Avx512F.FixupScalar(Vector128<float>, Vector128<float>, Vector128<int>, byte)", hash);
    }

    private static void M1213()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.FusedMultiplyAdd(In.V512f64(0), In.V512f64(7), In.V512f64(14), FloatRoundingMode.ToNegativeInfinity));
        hash = Hash.Add(hash, Avx512F.FusedMultiplyAdd(In.V512f64(11), In.V512f64(18), In.V512f64(25), FloatRoundingMode.ToZero));
        Check.Result(1213, "Avx512F.FusedMultiplyAdd(Vector512<double>, Vector512<double>, Vector512<double>, FloatRoundingMode)", hash);
    }

    private static void M1214()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.FusedMultiplyAdd(In.V512f32(0), In.V512f32(7), In.V512f32(14), FloatRoundingMode.ToNegativeInfinity));
        hash = Hash.Add(hash, Avx512F.FusedMultiplyAdd(In.V512f32(11), In.V512f32(18), In.V512f32(25), FloatRoundingMode.ToZero));
        Check.Result(1214, "Avx512F.FusedMultiplyAdd(Vector512<float>, Vector512<float>, Vector512<float>, FloatRoundingMode)", hash);
    }

    private static void M1215()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.FusedMultiplyAddNegated(In.V512f64(0), In.V512f64(7), In.V512f64(14), FloatRoundingMode.ToNegativeInfinity));
        hash = Hash.Add(hash, Avx512F.FusedMultiplyAddNegated(In.V512f64(11), In.V512f64(18), In.V512f64(25), FloatRoundingMode.ToZero));
        Check.Result(1215, "Avx512F.FusedMultiplyAddNegated(Vector512<double>, Vector512<double>, Vector512<double>, FloatRoundingMode)", hash);
    }

    private static void M1216()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.FusedMultiplyAddNegated(In.V512f32(0), In.V512f32(7), In.V512f32(14), FloatRoundingMode.ToNegativeInfinity));
        hash = Hash.Add(hash, Avx512F.FusedMultiplyAddNegated(In.V512f32(11), In.V512f32(18), In.V512f32(25), FloatRoundingMode.ToZero));
        Check.Result(1216, "Avx512F.FusedMultiplyAddNegated(Vector512<float>, Vector512<float>, Vector512<float>, FloatRoundingMode)", hash);
    }

    private static void M1217()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.FusedMultiplyAddNegatedScalar(In.V128f64(0), In.V128f64(7), In.V128f64(14), FloatRoundingMode.ToNegativeInfinity));
        hash = Hash.Add(hash, Avx512F.FusedMultiplyAddNegatedScalar(In.V128f64(11), In.V128f64(18), In.V128f64(25), FloatRoundingMode.ToZero));
        Check.Result(1217, "Avx512F.FusedMultiplyAddNegatedScalar(Vector128<double>, Vector128<double>, Vector128<double>, FloatRoundingMode)", hash);
    }

    private static void M1218()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.FusedMultiplyAddNegatedScalar(In.V128f32(0), In.V128f32(7), In.V128f32(14), FloatRoundingMode.ToNegativeInfinity));
        hash = Hash.Add(hash, Avx512F.FusedMultiplyAddNegatedScalar(In.V128f32(11), In.V128f32(18), In.V128f32(25), FloatRoundingMode.ToZero));
        Check.Result(1218, "Avx512F.FusedMultiplyAddNegatedScalar(Vector128<float>, Vector128<float>, Vector128<float>, FloatRoundingMode)", hash);
    }

    private static void M1219()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.FusedMultiplyAddScalar(In.V128f64(0), In.V128f64(7), In.V128f64(14), FloatRoundingMode.ToNegativeInfinity));
        hash = Hash.Add(hash, Avx512F.FusedMultiplyAddScalar(In.V128f64(11), In.V128f64(18), In.V128f64(25), FloatRoundingMode.ToZero));
        Check.Result(1219, "Avx512F.FusedMultiplyAddScalar(Vector128<double>, Vector128<double>, Vector128<double>, FloatRoundingMode)", hash);
    }

    private static void M1220()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.FusedMultiplyAddScalar(In.V128f32(0), In.V128f32(7), In.V128f32(14), FloatRoundingMode.ToNegativeInfinity));
        hash = Hash.Add(hash, Avx512F.FusedMultiplyAddScalar(In.V128f32(11), In.V128f32(18), In.V128f32(25), FloatRoundingMode.ToZero));
        Check.Result(1220, "Avx512F.FusedMultiplyAddScalar(Vector128<float>, Vector128<float>, Vector128<float>, FloatRoundingMode)", hash);
    }

    private static void M1221()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.FusedMultiplyAddSubtract(In.V512f64(0), In.V512f64(7), In.V512f64(14), FloatRoundingMode.ToNegativeInfinity));
        hash = Hash.Add(hash, Avx512F.FusedMultiplyAddSubtract(In.V512f64(11), In.V512f64(18), In.V512f64(25), FloatRoundingMode.ToZero));
        Check.Result(1221, "Avx512F.FusedMultiplyAddSubtract(Vector512<double>, Vector512<double>, Vector512<double>, FloatRoundingMode)", hash);
    }

    private static void M1222()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.FusedMultiplyAddSubtract(In.V512f32(0), In.V512f32(7), In.V512f32(14), FloatRoundingMode.ToNegativeInfinity));
        hash = Hash.Add(hash, Avx512F.FusedMultiplyAddSubtract(In.V512f32(11), In.V512f32(18), In.V512f32(25), FloatRoundingMode.ToZero));
        Check.Result(1222, "Avx512F.FusedMultiplyAddSubtract(Vector512<float>, Vector512<float>, Vector512<float>, FloatRoundingMode)", hash);
    }

    private static void M1223()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.FusedMultiplySubtract(In.V512f64(0), In.V512f64(7), In.V512f64(14), FloatRoundingMode.ToNegativeInfinity));
        hash = Hash.Add(hash, Avx512F.FusedMultiplySubtract(In.V512f64(11), In.V512f64(18), In.V512f64(25), FloatRoundingMode.ToZero));
        Check.Result(1223, "Avx512F.FusedMultiplySubtract(Vector512<double>, Vector512<double>, Vector512<double>, FloatRoundingMode)", hash);
    }

    private static void M1224()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.FusedMultiplySubtract(In.V512f32(0), In.V512f32(7), In.V512f32(14), FloatRoundingMode.ToNegativeInfinity));
        hash = Hash.Add(hash, Avx512F.FusedMultiplySubtract(In.V512f32(11), In.V512f32(18), In.V512f32(25), FloatRoundingMode.ToZero));
        Check.Result(1224, "Avx512F.FusedMultiplySubtract(Vector512<float>, Vector512<float>, Vector512<float>, FloatRoundingMode)", hash);
    }

    private static void M1225()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.FusedMultiplySubtractAdd(In.V512f64(0), In.V512f64(7), In.V512f64(14), FloatRoundingMode.ToNegativeInfinity));
        hash = Hash.Add(hash, Avx512F.FusedMultiplySubtractAdd(In.V512f64(11), In.V512f64(18), In.V512f64(25), FloatRoundingMode.ToZero));
        Check.Result(1225, "Avx512F.FusedMultiplySubtractAdd(Vector512<double>, Vector512<double>, Vector512<double>, FloatRoundingMode)", hash);
    }

    private static void M1226()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.FusedMultiplySubtractAdd(In.V512f32(0), In.V512f32(7), In.V512f32(14), FloatRoundingMode.ToNegativeInfinity));
        hash = Hash.Add(hash, Avx512F.FusedMultiplySubtractAdd(In.V512f32(11), In.V512f32(18), In.V512f32(25), FloatRoundingMode.ToZero));
        Check.Result(1226, "Avx512F.FusedMultiplySubtractAdd(Vector512<float>, Vector512<float>, Vector512<float>, FloatRoundingMode)", hash);
    }

    private static void M1227()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.FusedMultiplySubtractNegated(In.V512f64(0), In.V512f64(7), In.V512f64(14), FloatRoundingMode.ToNegativeInfinity));
        hash = Hash.Add(hash, Avx512F.FusedMultiplySubtractNegated(In.V512f64(11), In.V512f64(18), In.V512f64(25), FloatRoundingMode.ToZero));
        Check.Result(1227, "Avx512F.FusedMultiplySubtractNegated(Vector512<double>, Vector512<double>, Vector512<double>, FloatRoundingMode)", hash);
    }

    private static void M1228()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.FusedMultiplySubtractNegated(In.V512f32(0), In.V512f32(7), In.V512f32(14), FloatRoundingMode.ToNegativeInfinity));
        hash = Hash.Add(hash, Avx512F.FusedMultiplySubtractNegated(In.V512f32(11), In.V512f32(18), In.V512f32(25), FloatRoundingMode.ToZero));
        Check.Result(1228, "Avx512F.FusedMultiplySubtractNegated(Vector512<float>, Vector512<float>, Vector512<float>, FloatRoundingMode)", hash);
    }

    private static void M1229()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.FusedMultiplySubtractNegatedScalar(In.V128f64(0), In.V128f64(7), In.V128f64(14), FloatRoundingMode.ToNegativeInfinity));
        hash = Hash.Add(hash, Avx512F.FusedMultiplySubtractNegatedScalar(In.V128f64(11), In.V128f64(18), In.V128f64(25), FloatRoundingMode.ToZero));
        Check.Result(1229, "Avx512F.FusedMultiplySubtractNegatedScalar(Vector128<double>, Vector128<double>, Vector128<double>, FloatRoundingMode)", hash);
    }

    private static void M1230()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.FusedMultiplySubtractNegatedScalar(In.V128f32(0), In.V128f32(7), In.V128f32(14), FloatRoundingMode.ToNegativeInfinity));
        hash = Hash.Add(hash, Avx512F.FusedMultiplySubtractNegatedScalar(In.V128f32(11), In.V128f32(18), In.V128f32(25), FloatRoundingMode.ToZero));
        Check.Result(1230, "Avx512F.FusedMultiplySubtractNegatedScalar(Vector128<float>, Vector128<float>, Vector128<float>, FloatRoundingMode)", hash);
    }

    private static void M1231()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.FusedMultiplySubtractScalar(In.V128f64(0), In.V128f64(7), In.V128f64(14), FloatRoundingMode.ToNegativeInfinity));
        hash = Hash.Add(hash, Avx512F.FusedMultiplySubtractScalar(In.V128f64(11), In.V128f64(18), In.V128f64(25), FloatRoundingMode.ToZero));
        Check.Result(1231, "Avx512F.FusedMultiplySubtractScalar(Vector128<double>, Vector128<double>, Vector128<double>, FloatRoundingMode)", hash);
    }

    private static void M1232()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.FusedMultiplySubtractScalar(In.V128f32(0), In.V128f32(7), In.V128f32(14), FloatRoundingMode.ToNegativeInfinity));
        hash = Hash.Add(hash, Avx512F.FusedMultiplySubtractScalar(In.V128f32(11), In.V128f32(18), In.V128f32(25), FloatRoundingMode.ToZero));
        Check.Result(1232, "Avx512F.FusedMultiplySubtractScalar(Vector128<float>, Vector128<float>, Vector128<float>, FloatRoundingMode)", hash);
    }

    private static void M1233()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.GetExponentScalar(In.V128f64(0)));
        hash = Hash.Add(hash, Avx512F.GetExponentScalar(In.V128f64(11)));
        Check.Result(1233, "Avx512F.GetExponentScalar(Vector128<double>)", hash);
    }

    private static void M1234()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.GetExponentScalar(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Avx512F.GetExponentScalar(In.V128f64(11), In.V128f64(18)));
        Check.Result(1234, "Avx512F.GetExponentScalar(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1235()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.GetExponentScalar(In.V128f32(0)));
        hash = Hash.Add(hash, Avx512F.GetExponentScalar(In.V128f32(11)));
        Check.Result(1235, "Avx512F.GetExponentScalar(Vector128<float>)", hash);
    }

    private static void M1236()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.GetExponentScalar(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Avx512F.GetExponentScalar(In.V128f32(11), In.V128f32(18)));
        Check.Result(1236, "Avx512F.GetExponentScalar(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1237()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.GetMantissaScalar(In.V128f64(0), 10));
        hash = Hash.Add(hash, Avx512F.GetMantissaScalar(In.V128f64(11), 1));
        Check.Result(1237, "Avx512F.GetMantissaScalar(Vector128<double>, byte)", hash);
    }

    private static void M1238()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.GetMantissaScalar(In.V128f64(0), In.V128f64(7), 10));
        hash = Hash.Add(hash, Avx512F.GetMantissaScalar(In.V128f64(11), In.V128f64(18), 1));
        Check.Result(1238, "Avx512F.GetMantissaScalar(Vector128<double>, Vector128<double>, byte)", hash);
    }

    private static void M1239()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.GetMantissaScalar(In.V128f32(0), 10));
        hash = Hash.Add(hash, Avx512F.GetMantissaScalar(In.V128f32(11), 1));
        Check.Result(1239, "Avx512F.GetMantissaScalar(Vector128<float>, byte)", hash);
    }

    private static void M1240()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.GetMantissaScalar(In.V128f32(0), In.V128f32(7), 10));
        hash = Hash.Add(hash, Avx512F.GetMantissaScalar(In.V128f32(11), In.V128f32(18), 1));
        Check.Result(1240, "Avx512F.GetMantissaScalar(Vector128<float>, Vector128<float>, byte)", hash);
    }

    private static void M1241()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Multiply(In.V512f64(0), In.V512f64(7), FloatRoundingMode.ToEven));
        hash = Hash.Add(hash, Avx512F.Multiply(In.V512f64(11), In.V512f64(18), FloatRoundingMode.ToZero));
        Check.Result(1241, "Avx512F.Multiply(Vector512<double>, Vector512<double>, FloatRoundingMode)", hash);
    }

    private static void M1242()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Multiply(In.V512f32(0), In.V512f32(7), FloatRoundingMode.ToEven));
        hash = Hash.Add(hash, Avx512F.Multiply(In.V512f32(11), In.V512f32(18), FloatRoundingMode.ToZero));
        Check.Result(1242, "Avx512F.Multiply(Vector512<float>, Vector512<float>, FloatRoundingMode)", hash);
    }

    private static void M1243()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.MultiplyScalar(In.V128f64(0), In.V128f64(7), FloatRoundingMode.ToEven));
        hash = Hash.Add(hash, Avx512F.MultiplyScalar(In.V128f64(11), In.V128f64(18), FloatRoundingMode.ToZero));
        Check.Result(1243, "Avx512F.MultiplyScalar(Vector128<double>, Vector128<double>, FloatRoundingMode)", hash);
    }

    private static void M1244()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.MultiplyScalar(In.V128f32(0), In.V128f32(7), FloatRoundingMode.ToEven));
        hash = Hash.Add(hash, Avx512F.MultiplyScalar(In.V128f32(11), In.V128f32(18), FloatRoundingMode.ToZero));
        Check.Result(1244, "Avx512F.MultiplyScalar(Vector128<float>, Vector128<float>, FloatRoundingMode)", hash);
    }

    private static void M1245()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Reciprocal14Scalar(In.V128f64(0)));
        hash = Hash.Add(hash, Avx512F.Reciprocal14Scalar(In.V128f64(11)));
        Check.Result(1245, "Avx512F.Reciprocal14Scalar(Vector128<double>)", hash);
    }

    private static void M1246()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Reciprocal14Scalar(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Avx512F.Reciprocal14Scalar(In.V128f64(11), In.V128f64(18)));
        Check.Result(1246, "Avx512F.Reciprocal14Scalar(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1247()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Reciprocal14Scalar(In.V128f32(0)));
        hash = Hash.Add(hash, Avx512F.Reciprocal14Scalar(In.V128f32(11)));
        Check.Result(1247, "Avx512F.Reciprocal14Scalar(Vector128<float>)", hash);
    }

    private static void M1248()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Reciprocal14Scalar(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Avx512F.Reciprocal14Scalar(In.V128f32(11), In.V128f32(18)));
        Check.Result(1248, "Avx512F.Reciprocal14Scalar(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1249()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ReciprocalSqrt14Scalar(In.V128f64(0)));
        hash = Hash.Add(hash, Avx512F.ReciprocalSqrt14Scalar(In.V128f64(11)));
        Check.Result(1249, "Avx512F.ReciprocalSqrt14Scalar(Vector128<double>)", hash);
    }

    private static void M1250()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ReciprocalSqrt14Scalar(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Avx512F.ReciprocalSqrt14Scalar(In.V128f64(11), In.V128f64(18)));
        Check.Result(1250, "Avx512F.ReciprocalSqrt14Scalar(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1251()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ReciprocalSqrt14Scalar(In.V128f32(0)));
        hash = Hash.Add(hash, Avx512F.ReciprocalSqrt14Scalar(In.V128f32(11)));
        Check.Result(1251, "Avx512F.ReciprocalSqrt14Scalar(Vector128<float>)", hash);
    }

    private static void M1252()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ReciprocalSqrt14Scalar(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Avx512F.ReciprocalSqrt14Scalar(In.V128f32(11), In.V128f32(18)));
        Check.Result(1252, "Avx512F.ReciprocalSqrt14Scalar(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1253()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.RoundScaleScalar(In.V128f64(0), 178));
        hash = Hash.Add(hash, Avx512F.RoundScaleScalar(In.V128f64(11), 79));
        Check.Result(1253, "Avx512F.RoundScaleScalar(Vector128<double>, byte)", hash);
    }

    private static void M1254()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.RoundScaleScalar(In.V128f64(0), In.V128f64(7), 179));
        hash = Hash.Add(hash, Avx512F.RoundScaleScalar(In.V128f64(11), In.V128f64(18), 80));
        Check.Result(1254, "Avx512F.RoundScaleScalar(Vector128<double>, Vector128<double>, byte)", hash);
    }

    private static void M1255()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.RoundScaleScalar(In.V128f32(0), 178));
        hash = Hash.Add(hash, Avx512F.RoundScaleScalar(In.V128f32(11), 79));
        Check.Result(1255, "Avx512F.RoundScaleScalar(Vector128<float>, byte)", hash);
    }

    private static void M1256()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.RoundScaleScalar(In.V128f32(0), In.V128f32(7), 179));
        hash = Hash.Add(hash, Avx512F.RoundScaleScalar(In.V128f32(11), In.V128f32(18), 80));
        Check.Result(1256, "Avx512F.RoundScaleScalar(Vector128<float>, Vector128<float>, byte)", hash);
    }

    private static void M1257()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Scale(In.V512f64(0), In.V512f64(7), FloatRoundingMode.ToEven));
        hash = Hash.Add(hash, Avx512F.Scale(In.V512f64(11), In.V512f64(18), FloatRoundingMode.ToZero));
        Check.Result(1257, "Avx512F.Scale(Vector512<double>, Vector512<double>, FloatRoundingMode)", hash);
    }

    private static void M1258()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Scale(In.V512f32(0), In.V512f32(7), FloatRoundingMode.ToEven));
        hash = Hash.Add(hash, Avx512F.Scale(In.V512f32(11), In.V512f32(18), FloatRoundingMode.ToZero));
        Check.Result(1258, "Avx512F.Scale(Vector512<float>, Vector512<float>, FloatRoundingMode)", hash);
    }

    private static void M1259()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ScaleScalar(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Avx512F.ScaleScalar(In.V128f64(11), In.V128f64(18)));
        Check.Result(1259, "Avx512F.ScaleScalar(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1260()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ScaleScalar(In.V128f64(0), In.V128f64(7), FloatRoundingMode.ToEven));
        hash = Hash.Add(hash, Avx512F.ScaleScalar(In.V128f64(11), In.V128f64(18), FloatRoundingMode.ToZero));
        Check.Result(1260, "Avx512F.ScaleScalar(Vector128<double>, Vector128<double>, FloatRoundingMode)", hash);
    }

    private static void M1261()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ScaleScalar(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Avx512F.ScaleScalar(In.V128f32(11), In.V128f32(18)));
        Check.Result(1261, "Avx512F.ScaleScalar(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1262()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.ScaleScalar(In.V128f32(0), In.V128f32(7), FloatRoundingMode.ToEven));
        hash = Hash.Add(hash, Avx512F.ScaleScalar(In.V128f32(11), In.V128f32(18), FloatRoundingMode.ToZero));
        Check.Result(1262, "Avx512F.ScaleScalar(Vector128<float>, Vector128<float>, FloatRoundingMode)", hash);
    }

    private static void M1263()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Sqrt(In.V512f64(0), FloatRoundingMode.ToEven));
        hash = Hash.Add(hash, Avx512F.Sqrt(In.V512f64(11), FloatRoundingMode.ToZero));
        Check.Result(1263, "Avx512F.Sqrt(Vector512<double>, FloatRoundingMode)", hash);
    }

    private static void M1264()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Sqrt(In.V512f32(0), FloatRoundingMode.ToEven));
        hash = Hash.Add(hash, Avx512F.Sqrt(In.V512f32(11), FloatRoundingMode.ToZero));
        Check.Result(1264, "Avx512F.Sqrt(Vector512<float>, FloatRoundingMode)", hash);
    }

    private static void M1265()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.SqrtScalar(In.V128f64(0), In.V128f64(7), FloatRoundingMode.ToEven));
        hash = Hash.Add(hash, Avx512F.SqrtScalar(In.V128f64(11), In.V128f64(18), FloatRoundingMode.ToZero));
        Check.Result(1265, "Avx512F.SqrtScalar(Vector128<double>, Vector128<double>, FloatRoundingMode)", hash);
    }

    private static void M1266()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.SqrtScalar(In.V128f32(0), In.V128f32(7), FloatRoundingMode.ToEven));
        hash = Hash.Add(hash, Avx512F.SqrtScalar(In.V128f32(11), In.V128f32(18), FloatRoundingMode.ToZero));
        Check.Result(1266, "Avx512F.SqrtScalar(Vector128<float>, Vector128<float>, FloatRoundingMode)", hash);
    }

    private static void M1267()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Subtract(In.V512f64(0), In.V512f64(7), FloatRoundingMode.ToEven));
        hash = Hash.Add(hash, Avx512F.Subtract(In.V512f64(11), In.V512f64(18), FloatRoundingMode.ToZero));
        Check.Result(1267, "Avx512F.Subtract(Vector512<double>, Vector512<double>, FloatRoundingMode)", hash);
    }

    private static void M1268()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.Subtract(In.V512f32(0), In.V512f32(7), FloatRoundingMode.ToEven));
        hash = Hash.Add(hash, Avx512F.Subtract(In.V512f32(11), In.V512f32(18), FloatRoundingMode.ToZero));
        Check.Result(1268, "Avx512F.Subtract(Vector512<float>, Vector512<float>, FloatRoundingMode)", hash);
    }

    private static void M1269()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.SubtractScalar(In.V128f64(0), In.V128f64(7), FloatRoundingMode.ToEven));
        hash = Hash.Add(hash, Avx512F.SubtractScalar(In.V128f64(11), In.V128f64(18), FloatRoundingMode.ToZero));
        Check.Result(1269, "Avx512F.SubtractScalar(Vector128<double>, Vector128<double>, FloatRoundingMode)", hash);
    }

    private static void M1270()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.SubtractScalar(In.V128f32(0), In.V128f32(7), FloatRoundingMode.ToEven));
        hash = Hash.Add(hash, Avx512F.SubtractScalar(In.V128f32(11), In.V128f32(18), FloatRoundingMode.ToZero));
        Check.Result(1270, "Avx512F.SubtractScalar(Vector128<float>, Vector128<float>, FloatRoundingMode)", hash);
    }

    private static void M1271()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.CompareEqual(In.V512f32(0), In.V512f32(7)));
        hash = Hash.Add(hash, Avx512F.CompareEqual(In.V512f32(11), In.V512f32(18)));
        Check.Result(1271, "Avx512F.CompareEqual(Vector512<float>, Vector512<float>)", hash);
    }

    private static void M1272()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.CompareNotEqual(In.V512f32(0), In.V512f32(7)));
        hash = Hash.Add(hash, Avx512F.CompareNotEqual(In.V512f32(11), In.V512f32(18)));
        Check.Result(1272, "Avx512F.CompareNotEqual(Vector512<float>, Vector512<float>)", hash);
    }

    private static void M1273()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.CompareLessThan(In.V512f32(0), In.V512f32(7)));
        hash = Hash.Add(hash, Avx512F.CompareLessThan(In.V512f32(11), In.V512f32(18)));
        Check.Result(1273, "Avx512F.CompareLessThan(Vector512<float>, Vector512<float>)", hash);
    }

    private static void M1274()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.CompareLessThanOrEqual(In.V512f32(0), In.V512f32(7)));
        hash = Hash.Add(hash, Avx512F.CompareLessThanOrEqual(In.V512f32(11), In.V512f32(18)));
        Check.Result(1274, "Avx512F.CompareLessThanOrEqual(Vector512<float>, Vector512<float>)", hash);
    }

    private static void M1275()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.CompareGreaterThan(In.V512f32(0), In.V512f32(7)));
        hash = Hash.Add(hash, Avx512F.CompareGreaterThan(In.V512f32(11), In.V512f32(18)));
        Check.Result(1275, "Avx512F.CompareGreaterThan(Vector512<float>, Vector512<float>)", hash);
    }

    private static void M1276()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.CompareGreaterThanOrEqual(In.V512f32(0), In.V512f32(7)));
        hash = Hash.Add(hash, Avx512F.CompareGreaterThanOrEqual(In.V512f32(11), In.V512f32(18)));
        Check.Result(1276, "Avx512F.CompareGreaterThanOrEqual(Vector512<float>, Vector512<float>)", hash);
    }

    private static void M1277()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.CompareNotLessThan(In.V512f32(0), In.V512f32(7)));
        hash = Hash.Add(hash, Avx512F.CompareNotLessThan(In.V512f32(11), In.V512f32(18)));
        Check.Result(1277, "Avx512F.CompareNotLessThan(Vector512<float>, Vector512<float>)", hash);
    }

    private static void M1278()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.CompareNotLessThanOrEqual(In.V512f32(0), In.V512f32(7)));
        hash = Hash.Add(hash, Avx512F.CompareNotLessThanOrEqual(In.V512f32(11), In.V512f32(18)));
        Check.Result(1278, "Avx512F.CompareNotLessThanOrEqual(Vector512<float>, Vector512<float>)", hash);
    }

    private static void M1279()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.CompareNotGreaterThan(In.V512f32(0), In.V512f32(7)));
        hash = Hash.Add(hash, Avx512F.CompareNotGreaterThan(In.V512f32(11), In.V512f32(18)));
        Check.Result(1279, "Avx512F.CompareNotGreaterThan(Vector512<float>, Vector512<float>)", hash);
    }

    private static void M1280()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.CompareNotGreaterThanOrEqual(In.V512f32(0), In.V512f32(7)));
        hash = Hash.Add(hash, Avx512F.CompareNotGreaterThanOrEqual(In.V512f32(11), In.V512f32(18)));
        Check.Result(1280, "Avx512F.CompareNotGreaterThanOrEqual(Vector512<float>, Vector512<float>)", hash);
    }

    private static void M1281()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.CompareOrdered(In.V512f32(0), In.V512f32(7)));
        hash = Hash.Add(hash, Avx512F.CompareOrdered(In.V512f32(11), In.V512f32(18)));
        Check.Result(1281, "Avx512F.CompareOrdered(Vector512<float>, Vector512<float>)", hash);
    }

    private static void M1282()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.CompareUnordered(In.V512f32(0), In.V512f32(7)));
        hash = Hash.Add(hash, Avx512F.CompareUnordered(In.V512f32(11), In.V512f32(18)));
        Check.Result(1282, "Avx512F.CompareUnordered(Vector512<float>, Vector512<float>)", hash);
    }

    private static void M1283()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.CompareEqual(In.V512f64(0), In.V512f64(7)));
        hash = Hash.Add(hash, Avx512F.CompareEqual(In.V512f64(11), In.V512f64(18)));
        Check.Result(1283, "Avx512F.CompareEqual(Vector512<double>, Vector512<double>)", hash);
    }

    private static void M1284()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.CompareNotEqual(In.V512f64(0), In.V512f64(7)));
        hash = Hash.Add(hash, Avx512F.CompareNotEqual(In.V512f64(11), In.V512f64(18)));
        Check.Result(1284, "Avx512F.CompareNotEqual(Vector512<double>, Vector512<double>)", hash);
    }

    private static void M1285()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.CompareLessThan(In.V512f64(0), In.V512f64(7)));
        hash = Hash.Add(hash, Avx512F.CompareLessThan(In.V512f64(11), In.V512f64(18)));
        Check.Result(1285, "Avx512F.CompareLessThan(Vector512<double>, Vector512<double>)", hash);
    }

    private static void M1286()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.CompareLessThanOrEqual(In.V512f64(0), In.V512f64(7)));
        hash = Hash.Add(hash, Avx512F.CompareLessThanOrEqual(In.V512f64(11), In.V512f64(18)));
        Check.Result(1286, "Avx512F.CompareLessThanOrEqual(Vector512<double>, Vector512<double>)", hash);
    }

    private static void M1287()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.CompareGreaterThan(In.V512f64(0), In.V512f64(7)));
        hash = Hash.Add(hash, Avx512F.CompareGreaterThan(In.V512f64(11), In.V512f64(18)));
        Check.Result(1287, "Avx512F.CompareGreaterThan(Vector512<double>, Vector512<double>)", hash);
    }

    private static void M1288()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.CompareGreaterThanOrEqual(In.V512f64(0), In.V512f64(7)));
        hash = Hash.Add(hash, Avx512F.CompareGreaterThanOrEqual(In.V512f64(11), In.V512f64(18)));
        Check.Result(1288, "Avx512F.CompareGreaterThanOrEqual(Vector512<double>, Vector512<double>)", hash);
    }

    private static void M1289()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.CompareNotLessThan(In.V512f64(0), In.V512f64(7)));
        hash = Hash.Add(hash, Avx512F.CompareNotLessThan(In.V512f64(11), In.V512f64(18)));
        Check.Result(1289, "Avx512F.CompareNotLessThan(Vector512<double>, Vector512<double>)", hash);
    }

    private static void M1290()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.CompareNotLessThanOrEqual(In.V512f64(0), In.V512f64(7)));
        hash = Hash.Add(hash, Avx512F.CompareNotLessThanOrEqual(In.V512f64(11), In.V512f64(18)));
        Check.Result(1290, "Avx512F.CompareNotLessThanOrEqual(Vector512<double>, Vector512<double>)", hash);
    }

    private static void M1291()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.CompareNotGreaterThan(In.V512f64(0), In.V512f64(7)));
        hash = Hash.Add(hash, Avx512F.CompareNotGreaterThan(In.V512f64(11), In.V512f64(18)));
        Check.Result(1291, "Avx512F.CompareNotGreaterThan(Vector512<double>, Vector512<double>)", hash);
    }

    private static void M1292()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.CompareNotGreaterThanOrEqual(In.V512f64(0), In.V512f64(7)));
        hash = Hash.Add(hash, Avx512F.CompareNotGreaterThanOrEqual(In.V512f64(11), In.V512f64(18)));
        Check.Result(1292, "Avx512F.CompareNotGreaterThanOrEqual(Vector512<double>, Vector512<double>)", hash);
    }

    private static void M1293()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.CompareOrdered(In.V512f64(0), In.V512f64(7)));
        hash = Hash.Add(hash, Avx512F.CompareOrdered(In.V512f64(11), In.V512f64(18)));
        Check.Result(1293, "Avx512F.CompareOrdered(Vector512<double>, Vector512<double>)", hash);
    }

    private static void M1294()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.CompareUnordered(In.V512f64(0), In.V512f64(7)));
        hash = Hash.Add(hash, Avx512F.CompareUnordered(In.V512f64(11), In.V512f64(18)));
        Check.Result(1294, "Avx512F.CompareUnordered(Vector512<double>, Vector512<double>)", hash);
    }

    private static void M1295()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.Abs(In.V256i64(0)));
        hash = Hash.Add(hash, Avx512F.VL.Abs(In.V256i64(11)));
        Check.Result(1295, "Avx512F.VL.Abs(Vector256<long>)", hash);
    }

    private static void M1296()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.Max(In.V256i64(0), In.V256i64(7)));
        hash = Hash.Add(hash, Avx512F.VL.Max(In.V256i64(11), In.V256i64(18)));
        Check.Result(1296, "Avx512F.VL.Max(Vector256<long>, Vector256<long>)", hash);
    }

    private static void M1297()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.Max(In.V256u64(0), In.V256u64(7)));
        hash = Hash.Add(hash, Avx512F.VL.Max(In.V256u64(11), In.V256u64(18)));
        Check.Result(1297, "Avx512F.VL.Max(Vector256<ulong>, Vector256<ulong>)", hash);
    }

    private static void M1298()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.Min(In.V256i64(0), In.V256i64(7)));
        hash = Hash.Add(hash, Avx512F.VL.Min(In.V256i64(11), In.V256i64(18)));
        Check.Result(1298, "Avx512F.VL.Min(Vector256<long>, Vector256<long>)", hash);
    }

    private static void M1299()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.Min(In.V256u64(0), In.V256u64(7)));
        hash = Hash.Add(hash, Avx512F.VL.Min(In.V256u64(11), In.V256u64(18)));
        Check.Result(1299, "Avx512F.VL.Min(Vector256<ulong>, Vector256<ulong>)", hash);
    }

    private static void M1300()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ShiftRightArithmetic(In.V256i64(0), (byte)(Data.U8[10] & 31)));
        hash = Hash.Add(hash, Avx512F.VL.ShiftRightArithmetic(In.V256i64(11), (byte)(Data.U8[21] & 31)));
        Check.Result(1300, "Avx512F.VL.ShiftRightArithmetic(Vector256<long>, byte)", hash);
    }

    private static void M1301()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ShiftRightArithmetic(In.V256i64(0), In.Count128i64(0)));
        hash = Hash.Add(hash, Avx512F.VL.ShiftRightArithmetic(In.V256i64(11), In.Count128i64(1)));
        Check.Result(1301, "Avx512F.VL.ShiftRightArithmetic(Vector256<long>, Vector128<long>)", hash);
    }

    private static void M1302()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ShiftRightArithmeticVariable(In.V256i64(0), In.Count256u64(0)));
        hash = Hash.Add(hash, Avx512F.VL.ShiftRightArithmeticVariable(In.V256i64(11), In.Count256u64(1)));
        Check.Result(1302, "Avx512F.VL.ShiftRightArithmeticVariable(Vector256<long>, Vector256<ulong>)", hash);
    }

    private static void M1303()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.RotateLeft(In.V256i32(0), 3));
        hash = Hash.Add(hash, Avx512F.VL.RotateLeft(In.V256i32(11), 5));
        Check.Result(1303, "Avx512F.VL.RotateLeft(Vector256<int>, byte)", hash);
    }

    private static void M1304()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.RotateLeft(In.V256u32(0), 3));
        hash = Hash.Add(hash, Avx512F.VL.RotateLeft(In.V256u32(11), 5));
        Check.Result(1304, "Avx512F.VL.RotateLeft(Vector256<uint>, byte)", hash);
    }

    private static void M1305()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.RotateLeft(In.V256i64(0), 3));
        hash = Hash.Add(hash, Avx512F.VL.RotateLeft(In.V256i64(11), 5));
        Check.Result(1305, "Avx512F.VL.RotateLeft(Vector256<long>, byte)", hash);
    }

    private static void M1306()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.RotateLeft(In.V256u64(0), 3));
        hash = Hash.Add(hash, Avx512F.VL.RotateLeft(In.V256u64(11), 5));
        Check.Result(1306, "Avx512F.VL.RotateLeft(Vector256<ulong>, byte)", hash);
    }

    private static void M1307()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.RotateLeftVariable(In.V256i32(0), In.Count256u32(0)));
        hash = Hash.Add(hash, Avx512F.VL.RotateLeftVariable(In.V256i32(11), In.Count256u32(1)));
        Check.Result(1307, "Avx512F.VL.RotateLeftVariable(Vector256<int>, Vector256<uint>)", hash);
    }

    private static void M1308()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.RotateLeftVariable(In.V256u32(0), In.Count256u32(0)));
        hash = Hash.Add(hash, Avx512F.VL.RotateLeftVariable(In.V256u32(11), In.Count256u32(1)));
        Check.Result(1308, "Avx512F.VL.RotateLeftVariable(Vector256<uint>, Vector256<uint>)", hash);
    }

    private static void M1309()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.RotateLeftVariable(In.V256i64(0), In.Count256u64(0)));
        hash = Hash.Add(hash, Avx512F.VL.RotateLeftVariable(In.V256i64(11), In.Count256u64(1)));
        Check.Result(1309, "Avx512F.VL.RotateLeftVariable(Vector256<long>, Vector256<ulong>)", hash);
    }

    private static void M1310()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.RotateLeftVariable(In.V256u64(0), In.Count256u64(0)));
        hash = Hash.Add(hash, Avx512F.VL.RotateLeftVariable(In.V256u64(11), In.Count256u64(1)));
        Check.Result(1310, "Avx512F.VL.RotateLeftVariable(Vector256<ulong>, Vector256<ulong>)", hash);
    }

    private static void M1311()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.RotateRight(In.V256i32(0), 3));
        hash = Hash.Add(hash, Avx512F.VL.RotateRight(In.V256i32(11), 5));
        Check.Result(1311, "Avx512F.VL.RotateRight(Vector256<int>, byte)", hash);
    }

    private static void M1312()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.RotateRight(In.V256u32(0), 3));
        hash = Hash.Add(hash, Avx512F.VL.RotateRight(In.V256u32(11), 5));
        Check.Result(1312, "Avx512F.VL.RotateRight(Vector256<uint>, byte)", hash);
    }

    private static void M1313()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.RotateRight(In.V256i64(0), 3));
        hash = Hash.Add(hash, Avx512F.VL.RotateRight(In.V256i64(11), 5));
        Check.Result(1313, "Avx512F.VL.RotateRight(Vector256<long>, byte)", hash);
    }

    private static void M1314()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.RotateRight(In.V256u64(0), 3));
        hash = Hash.Add(hash, Avx512F.VL.RotateRight(In.V256u64(11), 5));
        Check.Result(1314, "Avx512F.VL.RotateRight(Vector256<ulong>, byte)", hash);
    }

    private static void M1315()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.RotateRightVariable(In.V256i32(0), In.Count256u32(0)));
        hash = Hash.Add(hash, Avx512F.VL.RotateRightVariable(In.V256i32(11), In.Count256u32(1)));
        Check.Result(1315, "Avx512F.VL.RotateRightVariable(Vector256<int>, Vector256<uint>)", hash);
    }

    private static void M1316()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.RotateRightVariable(In.V256u32(0), In.Count256u32(0)));
        hash = Hash.Add(hash, Avx512F.VL.RotateRightVariable(In.V256u32(11), In.Count256u32(1)));
        Check.Result(1316, "Avx512F.VL.RotateRightVariable(Vector256<uint>, Vector256<uint>)", hash);
    }

    private static void M1317()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.RotateRightVariable(In.V256i64(0), In.Count256u64(0)));
        hash = Hash.Add(hash, Avx512F.VL.RotateRightVariable(In.V256i64(11), In.Count256u64(1)));
        Check.Result(1317, "Avx512F.VL.RotateRightVariable(Vector256<long>, Vector256<ulong>)", hash);
    }

    private static void M1318()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.RotateRightVariable(In.V256u64(0), In.Count256u64(0)));
        hash = Hash.Add(hash, Avx512F.VL.RotateRightVariable(In.V256u64(11), In.Count256u64(1)));
        Check.Result(1318, "Avx512F.VL.RotateRightVariable(Vector256<ulong>, Vector256<ulong>)", hash);
    }

    private static void M1319()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.TernaryLogic(In.V256i8(0), In.V256i8(7), In.V256i8(14), 180));
        hash = Hash.Add(hash, Avx512F.VL.TernaryLogic(In.V256i8(11), In.V256i8(18), In.V256i8(25), 81));
        Check.Result(1319, "Avx512F.VL.TernaryLogic(Vector256<sbyte>, Vector256<sbyte>, Vector256<sbyte>, byte)", hash);
    }

    private static void M1320()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.TernaryLogic(In.V256u8(0), In.V256u8(7), In.V256u8(14), 180));
        hash = Hash.Add(hash, Avx512F.VL.TernaryLogic(In.V256u8(11), In.V256u8(18), In.V256u8(25), 81));
        Check.Result(1320, "Avx512F.VL.TernaryLogic(Vector256<byte>, Vector256<byte>, Vector256<byte>, byte)", hash);
    }

    private static void M1321()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.TernaryLogic(In.V256i16(0), In.V256i16(7), In.V256i16(14), 180));
        hash = Hash.Add(hash, Avx512F.VL.TernaryLogic(In.V256i16(11), In.V256i16(18), In.V256i16(25), 81));
        Check.Result(1321, "Avx512F.VL.TernaryLogic(Vector256<short>, Vector256<short>, Vector256<short>, byte)", hash);
    }

    private static void M1322()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.TernaryLogic(In.V256u16(0), In.V256u16(7), In.V256u16(14), 180));
        hash = Hash.Add(hash, Avx512F.VL.TernaryLogic(In.V256u16(11), In.V256u16(18), In.V256u16(25), 81));
        Check.Result(1322, "Avx512F.VL.TernaryLogic(Vector256<ushort>, Vector256<ushort>, Vector256<ushort>, byte)", hash);
    }

    private static void M1323()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.TernaryLogic(In.V256i32(0), In.V256i32(7), In.V256i32(14), 180));
        hash = Hash.Add(hash, Avx512F.VL.TernaryLogic(In.V256i32(11), In.V256i32(18), In.V256i32(25), 81));
        Check.Result(1323, "Avx512F.VL.TernaryLogic(Vector256<int>, Vector256<int>, Vector256<int>, byte)", hash);
    }

    private static void M1324()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.TernaryLogic(In.V256u32(0), In.V256u32(7), In.V256u32(14), 180));
        hash = Hash.Add(hash, Avx512F.VL.TernaryLogic(In.V256u32(11), In.V256u32(18), In.V256u32(25), 81));
        Check.Result(1324, "Avx512F.VL.TernaryLogic(Vector256<uint>, Vector256<uint>, Vector256<uint>, byte)", hash);
    }

    private static void M1325()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.TernaryLogic(In.V256i64(0), In.V256i64(7), In.V256i64(14), 180));
        hash = Hash.Add(hash, Avx512F.VL.TernaryLogic(In.V256i64(11), In.V256i64(18), In.V256i64(25), 81));
        Check.Result(1325, "Avx512F.VL.TernaryLogic(Vector256<long>, Vector256<long>, Vector256<long>, byte)", hash);
    }

    private static void M1326()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.TernaryLogic(In.V256u64(0), In.V256u64(7), In.V256u64(14), 180));
        hash = Hash.Add(hash, Avx512F.VL.TernaryLogic(In.V256u64(11), In.V256u64(18), In.V256u64(25), 81));
        Check.Result(1326, "Avx512F.VL.TernaryLogic(Vector256<ulong>, Vector256<ulong>, Vector256<ulong>, byte)", hash);
    }

    private static void M1327()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareEqual(In.V256i32(0), In.V256i32(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareEqual(In.V256i32(11), In.V256i32(18)));
        Check.Result(1327, "Avx512F.VL.CompareEqual(Vector256<int>, Vector256<int>)", hash);
    }

    private static void M1328()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareEqual(In.V256u32(0), In.V256u32(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareEqual(In.V256u32(11), In.V256u32(18)));
        Check.Result(1328, "Avx512F.VL.CompareEqual(Vector256<uint>, Vector256<uint>)", hash);
    }

    private static void M1329()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareEqual(In.V256i64(0), In.V256i64(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareEqual(In.V256i64(11), In.V256i64(18)));
        Check.Result(1329, "Avx512F.VL.CompareEqual(Vector256<long>, Vector256<long>)", hash);
    }

    private static void M1330()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareEqual(In.V256u64(0), In.V256u64(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareEqual(In.V256u64(11), In.V256u64(18)));
        Check.Result(1330, "Avx512F.VL.CompareEqual(Vector256<ulong>, Vector256<ulong>)", hash);
    }

    private static void M1331()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareGreaterThan(In.V256i32(0), In.V256i32(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareGreaterThan(In.V256i32(11), In.V256i32(18)));
        Check.Result(1331, "Avx512F.VL.CompareGreaterThan(Vector256<int>, Vector256<int>)", hash);
    }

    private static void M1332()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareGreaterThan(In.V256u32(0), In.V256u32(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareGreaterThan(In.V256u32(11), In.V256u32(18)));
        Check.Result(1332, "Avx512F.VL.CompareGreaterThan(Vector256<uint>, Vector256<uint>)", hash);
    }

    private static void M1333()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareGreaterThan(In.V256i64(0), In.V256i64(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareGreaterThan(In.V256i64(11), In.V256i64(18)));
        Check.Result(1333, "Avx512F.VL.CompareGreaterThan(Vector256<long>, Vector256<long>)", hash);
    }

    private static void M1334()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareGreaterThan(In.V256u64(0), In.V256u64(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareGreaterThan(In.V256u64(11), In.V256u64(18)));
        Check.Result(1334, "Avx512F.VL.CompareGreaterThan(Vector256<ulong>, Vector256<ulong>)", hash);
    }

    private static void M1335()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareGreaterThanOrEqual(In.V256i32(0), In.V256i32(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareGreaterThanOrEqual(In.V256i32(11), In.V256i32(18)));
        Check.Result(1335, "Avx512F.VL.CompareGreaterThanOrEqual(Vector256<int>, Vector256<int>)", hash);
    }

    private static void M1336()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareGreaterThanOrEqual(In.V256u32(0), In.V256u32(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareGreaterThanOrEqual(In.V256u32(11), In.V256u32(18)));
        Check.Result(1336, "Avx512F.VL.CompareGreaterThanOrEqual(Vector256<uint>, Vector256<uint>)", hash);
    }

    private static void M1337()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareGreaterThanOrEqual(In.V256i64(0), In.V256i64(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareGreaterThanOrEqual(In.V256i64(11), In.V256i64(18)));
        Check.Result(1337, "Avx512F.VL.CompareGreaterThanOrEqual(Vector256<long>, Vector256<long>)", hash);
    }

    private static void M1338()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareGreaterThanOrEqual(In.V256u64(0), In.V256u64(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareGreaterThanOrEqual(In.V256u64(11), In.V256u64(18)));
        Check.Result(1338, "Avx512F.VL.CompareGreaterThanOrEqual(Vector256<ulong>, Vector256<ulong>)", hash);
    }

    private static void M1339()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareLessThan(In.V256i32(0), In.V256i32(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareLessThan(In.V256i32(11), In.V256i32(18)));
        Check.Result(1339, "Avx512F.VL.CompareLessThan(Vector256<int>, Vector256<int>)", hash);
    }

    private static void M1340()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareLessThan(In.V256u32(0), In.V256u32(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareLessThan(In.V256u32(11), In.V256u32(18)));
        Check.Result(1340, "Avx512F.VL.CompareLessThan(Vector256<uint>, Vector256<uint>)", hash);
    }

    private static void M1341()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareLessThan(In.V256i64(0), In.V256i64(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareLessThan(In.V256i64(11), In.V256i64(18)));
        Check.Result(1341, "Avx512F.VL.CompareLessThan(Vector256<long>, Vector256<long>)", hash);
    }

    private static void M1342()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareLessThan(In.V256u64(0), In.V256u64(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareLessThan(In.V256u64(11), In.V256u64(18)));
        Check.Result(1342, "Avx512F.VL.CompareLessThan(Vector256<ulong>, Vector256<ulong>)", hash);
    }

    private static void M1343()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareLessThanOrEqual(In.V256i32(0), In.V256i32(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareLessThanOrEqual(In.V256i32(11), In.V256i32(18)));
        Check.Result(1343, "Avx512F.VL.CompareLessThanOrEqual(Vector256<int>, Vector256<int>)", hash);
    }

    private static void M1344()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareLessThanOrEqual(In.V256u32(0), In.V256u32(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareLessThanOrEqual(In.V256u32(11), In.V256u32(18)));
        Check.Result(1344, "Avx512F.VL.CompareLessThanOrEqual(Vector256<uint>, Vector256<uint>)", hash);
    }

    private static void M1345()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareLessThanOrEqual(In.V256i64(0), In.V256i64(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareLessThanOrEqual(In.V256i64(11), In.V256i64(18)));
        Check.Result(1345, "Avx512F.VL.CompareLessThanOrEqual(Vector256<long>, Vector256<long>)", hash);
    }

    private static void M1346()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareLessThanOrEqual(In.V256u64(0), In.V256u64(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareLessThanOrEqual(In.V256u64(11), In.V256u64(18)));
        Check.Result(1346, "Avx512F.VL.CompareLessThanOrEqual(Vector256<ulong>, Vector256<ulong>)", hash);
    }

    private static void M1347()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareNotEqual(In.V256i32(0), In.V256i32(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareNotEqual(In.V256i32(11), In.V256i32(18)));
        Check.Result(1347, "Avx512F.VL.CompareNotEqual(Vector256<int>, Vector256<int>)", hash);
    }

    private static void M1348()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareNotEqual(In.V256u32(0), In.V256u32(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareNotEqual(In.V256u32(11), In.V256u32(18)));
        Check.Result(1348, "Avx512F.VL.CompareNotEqual(Vector256<uint>, Vector256<uint>)", hash);
    }

    private static void M1349()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareNotEqual(In.V256i64(0), In.V256i64(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareNotEqual(In.V256i64(11), In.V256i64(18)));
        Check.Result(1349, "Avx512F.VL.CompareNotEqual(Vector256<long>, Vector256<long>)", hash);
    }

    private static void M1350()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareNotEqual(In.V256u64(0), In.V256u64(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareNotEqual(In.V256u64(11), In.V256u64(18)));
        Check.Result(1350, "Avx512F.VL.CompareNotEqual(Vector256<ulong>, Vector256<ulong>)", hash);
    }

    private static void M1351()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector256Single(In.V256u32(0)));
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector256Single(In.V256u32(11)));
        Check.Result(1351, "Avx512F.VL.ConvertToVector256Single(Vector256<uint>)", hash);
    }

    private static void M1352()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector256UInt32(In.V256f32(0)));
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector256UInt32(In.V256f32(11)));
        Check.Result(1352, "Avx512F.VL.ConvertToVector256UInt32(Vector256<float>)", hash);
    }

    private static void M1353()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector256UInt32WithTruncation(In.V256f32(0)));
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector256UInt32WithTruncation(In.V256f32(11)));
        Check.Result(1353, "Avx512F.VL.ConvertToVector256UInt32WithTruncation(Vector256<float>)", hash);
    }

    private static void M1354()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector256Double(In.V128u32(0)));
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector256Double(In.V128u32(11)));
        Check.Result(1354, "Avx512F.VL.ConvertToVector256Double(Vector128<uint>)", hash);
    }

    private static void M1355()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.PermuteVar8x32x2(In.V256i32(0), In.V256i32(7), In.V256i32(14)));
        hash = Hash.Add(hash, Avx512F.VL.PermuteVar8x32x2(In.V256i32(11), In.V256i32(18), In.V256i32(25)));
        Check.Result(1355, "Avx512F.VL.PermuteVar8x32x2(Vector256<int>, Vector256<int>, Vector256<int>)", hash);
    }

    private static void M1356()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.PermuteVar8x32x2(In.V256u32(0), In.V256u32(7), In.V256u32(14)));
        hash = Hash.Add(hash, Avx512F.VL.PermuteVar8x32x2(In.V256u32(11), In.V256u32(18), In.V256u32(25)));
        Check.Result(1356, "Avx512F.VL.PermuteVar8x32x2(Vector256<uint>, Vector256<uint>, Vector256<uint>)", hash);
    }

    private static void M1357()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.PermuteVar4x64x2(In.V256i64(0), In.V256i64(7), In.V256i64(14)));
        hash = Hash.Add(hash, Avx512F.VL.PermuteVar4x64x2(In.V256i64(11), In.V256i64(18), In.V256i64(25)));
        Check.Result(1357, "Avx512F.VL.PermuteVar4x64x2(Vector256<long>, Vector256<long>, Vector256<long>)", hash);
    }

    private static void M1358()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.PermuteVar4x64x2(In.V256u64(0), In.V256u64(7), In.V256u64(14)));
        hash = Hash.Add(hash, Avx512F.VL.PermuteVar4x64x2(In.V256u64(11), In.V256u64(18), In.V256u64(25)));
        Check.Result(1358, "Avx512F.VL.PermuteVar4x64x2(Vector256<ulong>, Vector256<ulong>, Vector256<ulong>)", hash);
    }

    private static void M1359()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.Abs(In.V128i64(0)));
        hash = Hash.Add(hash, Avx512F.VL.Abs(In.V128i64(11)));
        Check.Result(1359, "Avx512F.VL.Abs(Vector128<long>)", hash);
    }

    private static void M1360()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.Max(In.V128i64(0), In.V128i64(7)));
        hash = Hash.Add(hash, Avx512F.VL.Max(In.V128i64(11), In.V128i64(18)));
        Check.Result(1360, "Avx512F.VL.Max(Vector128<long>, Vector128<long>)", hash);
    }

    private static void M1361()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.Max(In.V128u64(0), In.V128u64(7)));
        hash = Hash.Add(hash, Avx512F.VL.Max(In.V128u64(11), In.V128u64(18)));
        Check.Result(1361, "Avx512F.VL.Max(Vector128<ulong>, Vector128<ulong>)", hash);
    }

    private static void M1362()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.Min(In.V128i64(0), In.V128i64(7)));
        hash = Hash.Add(hash, Avx512F.VL.Min(In.V128i64(11), In.V128i64(18)));
        Check.Result(1362, "Avx512F.VL.Min(Vector128<long>, Vector128<long>)", hash);
    }

    private static void M1363()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.Min(In.V128u64(0), In.V128u64(7)));
        hash = Hash.Add(hash, Avx512F.VL.Min(In.V128u64(11), In.V128u64(18)));
        Check.Result(1363, "Avx512F.VL.Min(Vector128<ulong>, Vector128<ulong>)", hash);
    }

    private static void M1364()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ShiftRightArithmetic(In.V128i64(0), (byte)(Data.U8[10] & 31)));
        hash = Hash.Add(hash, Avx512F.VL.ShiftRightArithmetic(In.V128i64(11), (byte)(Data.U8[21] & 31)));
        Check.Result(1364, "Avx512F.VL.ShiftRightArithmetic(Vector128<long>, byte)", hash);
    }

    private static void M1365()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ShiftRightArithmetic(In.V128i64(0), In.Count128i64(0)));
        hash = Hash.Add(hash, Avx512F.VL.ShiftRightArithmetic(In.V128i64(11), In.Count128i64(1)));
        Check.Result(1365, "Avx512F.VL.ShiftRightArithmetic(Vector128<long>, Vector128<long>)", hash);
    }

    private static void M1366()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ShiftRightArithmeticVariable(In.V128i64(0), In.Count128u64(0)));
        hash = Hash.Add(hash, Avx512F.VL.ShiftRightArithmeticVariable(In.V128i64(11), In.Count128u64(1)));
        Check.Result(1366, "Avx512F.VL.ShiftRightArithmeticVariable(Vector128<long>, Vector128<ulong>)", hash);
    }

    private static void M1367()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.RotateLeft(In.V128i32(0), 3));
        hash = Hash.Add(hash, Avx512F.VL.RotateLeft(In.V128i32(11), 5));
        Check.Result(1367, "Avx512F.VL.RotateLeft(Vector128<int>, byte)", hash);
    }

    private static void M1368()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.RotateLeft(In.V128u32(0), 3));
        hash = Hash.Add(hash, Avx512F.VL.RotateLeft(In.V128u32(11), 5));
        Check.Result(1368, "Avx512F.VL.RotateLeft(Vector128<uint>, byte)", hash);
    }

    private static void M1369()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.RotateLeft(In.V128i64(0), 3));
        hash = Hash.Add(hash, Avx512F.VL.RotateLeft(In.V128i64(11), 5));
        Check.Result(1369, "Avx512F.VL.RotateLeft(Vector128<long>, byte)", hash);
    }

    private static void M1370()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.RotateLeft(In.V128u64(0), 3));
        hash = Hash.Add(hash, Avx512F.VL.RotateLeft(In.V128u64(11), 5));
        Check.Result(1370, "Avx512F.VL.RotateLeft(Vector128<ulong>, byte)", hash);
    }

    private static void M1371()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.RotateLeftVariable(In.V128i32(0), In.Count128u32(0)));
        hash = Hash.Add(hash, Avx512F.VL.RotateLeftVariable(In.V128i32(11), In.Count128u32(1)));
        Check.Result(1371, "Avx512F.VL.RotateLeftVariable(Vector128<int>, Vector128<uint>)", hash);
    }

    private static void M1372()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.RotateLeftVariable(In.V128u32(0), In.Count128u32(0)));
        hash = Hash.Add(hash, Avx512F.VL.RotateLeftVariable(In.V128u32(11), In.Count128u32(1)));
        Check.Result(1372, "Avx512F.VL.RotateLeftVariable(Vector128<uint>, Vector128<uint>)", hash);
    }

    private static void M1373()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.RotateLeftVariable(In.V128i64(0), In.Count128u64(0)));
        hash = Hash.Add(hash, Avx512F.VL.RotateLeftVariable(In.V128i64(11), In.Count128u64(1)));
        Check.Result(1373, "Avx512F.VL.RotateLeftVariable(Vector128<long>, Vector128<ulong>)", hash);
    }

    private static void M1374()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.RotateLeftVariable(In.V128u64(0), In.Count128u64(0)));
        hash = Hash.Add(hash, Avx512F.VL.RotateLeftVariable(In.V128u64(11), In.Count128u64(1)));
        Check.Result(1374, "Avx512F.VL.RotateLeftVariable(Vector128<ulong>, Vector128<ulong>)", hash);
    }

    private static void M1375()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.RotateRight(In.V128i32(0), 3));
        hash = Hash.Add(hash, Avx512F.VL.RotateRight(In.V128i32(11), 5));
        Check.Result(1375, "Avx512F.VL.RotateRight(Vector128<int>, byte)", hash);
    }

    private static void M1376()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.RotateRight(In.V128u32(0), 3));
        hash = Hash.Add(hash, Avx512F.VL.RotateRight(In.V128u32(11), 5));
        Check.Result(1376, "Avx512F.VL.RotateRight(Vector128<uint>, byte)", hash);
    }

    private static void M1377()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.RotateRight(In.V128i64(0), 3));
        hash = Hash.Add(hash, Avx512F.VL.RotateRight(In.V128i64(11), 5));
        Check.Result(1377, "Avx512F.VL.RotateRight(Vector128<long>, byte)", hash);
    }

    private static void M1378()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.RotateRight(In.V128u64(0), 3));
        hash = Hash.Add(hash, Avx512F.VL.RotateRight(In.V128u64(11), 5));
        Check.Result(1378, "Avx512F.VL.RotateRight(Vector128<ulong>, byte)", hash);
    }

    private static void M1379()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.RotateRightVariable(In.V128i32(0), In.Count128u32(0)));
        hash = Hash.Add(hash, Avx512F.VL.RotateRightVariable(In.V128i32(11), In.Count128u32(1)));
        Check.Result(1379, "Avx512F.VL.RotateRightVariable(Vector128<int>, Vector128<uint>)", hash);
    }

    private static void M1380()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.RotateRightVariable(In.V128u32(0), In.Count128u32(0)));
        hash = Hash.Add(hash, Avx512F.VL.RotateRightVariable(In.V128u32(11), In.Count128u32(1)));
        Check.Result(1380, "Avx512F.VL.RotateRightVariable(Vector128<uint>, Vector128<uint>)", hash);
    }

    private static void M1381()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.RotateRightVariable(In.V128i64(0), In.Count128u64(0)));
        hash = Hash.Add(hash, Avx512F.VL.RotateRightVariable(In.V128i64(11), In.Count128u64(1)));
        Check.Result(1381, "Avx512F.VL.RotateRightVariable(Vector128<long>, Vector128<ulong>)", hash);
    }

    private static void M1382()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.RotateRightVariable(In.V128u64(0), In.Count128u64(0)));
        hash = Hash.Add(hash, Avx512F.VL.RotateRightVariable(In.V128u64(11), In.Count128u64(1)));
        Check.Result(1382, "Avx512F.VL.RotateRightVariable(Vector128<ulong>, Vector128<ulong>)", hash);
    }

    private static void M1383()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.TernaryLogic(In.V128i8(0), In.V128i8(7), In.V128i8(14), 180));
        hash = Hash.Add(hash, Avx512F.VL.TernaryLogic(In.V128i8(11), In.V128i8(18), In.V128i8(25), 81));
        Check.Result(1383, "Avx512F.VL.TernaryLogic(Vector128<sbyte>, Vector128<sbyte>, Vector128<sbyte>, byte)", hash);
    }

    private static void M1384()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.TernaryLogic(In.V128u8(0), In.V128u8(7), In.V128u8(14), 180));
        hash = Hash.Add(hash, Avx512F.VL.TernaryLogic(In.V128u8(11), In.V128u8(18), In.V128u8(25), 81));
        Check.Result(1384, "Avx512F.VL.TernaryLogic(Vector128<byte>, Vector128<byte>, Vector128<byte>, byte)", hash);
    }

    private static void M1385()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.TernaryLogic(In.V128i16(0), In.V128i16(7), In.V128i16(14), 180));
        hash = Hash.Add(hash, Avx512F.VL.TernaryLogic(In.V128i16(11), In.V128i16(18), In.V128i16(25), 81));
        Check.Result(1385, "Avx512F.VL.TernaryLogic(Vector128<short>, Vector128<short>, Vector128<short>, byte)", hash);
    }

    private static void M1386()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.TernaryLogic(In.V128u16(0), In.V128u16(7), In.V128u16(14), 180));
        hash = Hash.Add(hash, Avx512F.VL.TernaryLogic(In.V128u16(11), In.V128u16(18), In.V128u16(25), 81));
        Check.Result(1386, "Avx512F.VL.TernaryLogic(Vector128<ushort>, Vector128<ushort>, Vector128<ushort>, byte)", hash);
    }

    private static void M1387()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.TernaryLogic(In.V128i32(0), In.V128i32(7), In.V128i32(14), 180));
        hash = Hash.Add(hash, Avx512F.VL.TernaryLogic(In.V128i32(11), In.V128i32(18), In.V128i32(25), 81));
        Check.Result(1387, "Avx512F.VL.TernaryLogic(Vector128<int>, Vector128<int>, Vector128<int>, byte)", hash);
    }

    private static void M1388()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.TernaryLogic(In.V128u32(0), In.V128u32(7), In.V128u32(14), 180));
        hash = Hash.Add(hash, Avx512F.VL.TernaryLogic(In.V128u32(11), In.V128u32(18), In.V128u32(25), 81));
        Check.Result(1388, "Avx512F.VL.TernaryLogic(Vector128<uint>, Vector128<uint>, Vector128<uint>, byte)", hash);
    }

    private static void M1389()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.TernaryLogic(In.V128i64(0), In.V128i64(7), In.V128i64(14), 180));
        hash = Hash.Add(hash, Avx512F.VL.TernaryLogic(In.V128i64(11), In.V128i64(18), In.V128i64(25), 81));
        Check.Result(1389, "Avx512F.VL.TernaryLogic(Vector128<long>, Vector128<long>, Vector128<long>, byte)", hash);
    }

    private static void M1390()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.TernaryLogic(In.V128u64(0), In.V128u64(7), In.V128u64(14), 180));
        hash = Hash.Add(hash, Avx512F.VL.TernaryLogic(In.V128u64(11), In.V128u64(18), In.V128u64(25), 81));
        Check.Result(1390, "Avx512F.VL.TernaryLogic(Vector128<ulong>, Vector128<ulong>, Vector128<ulong>, byte)", hash);
    }

    private static void M1391()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareEqual(In.V128i32(0), In.V128i32(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareEqual(In.V128i32(11), In.V128i32(18)));
        Check.Result(1391, "Avx512F.VL.CompareEqual(Vector128<int>, Vector128<int>)", hash);
    }

    private static void M1392()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareEqual(In.V128u32(0), In.V128u32(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareEqual(In.V128u32(11), In.V128u32(18)));
        Check.Result(1392, "Avx512F.VL.CompareEqual(Vector128<uint>, Vector128<uint>)", hash);
    }

    private static void M1393()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareEqual(In.V128i64(0), In.V128i64(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareEqual(In.V128i64(11), In.V128i64(18)));
        Check.Result(1393, "Avx512F.VL.CompareEqual(Vector128<long>, Vector128<long>)", hash);
    }

    private static void M1394()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareEqual(In.V128u64(0), In.V128u64(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareEqual(In.V128u64(11), In.V128u64(18)));
        Check.Result(1394, "Avx512F.VL.CompareEqual(Vector128<ulong>, Vector128<ulong>)", hash);
    }

    private static void M1395()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareGreaterThan(In.V128i32(0), In.V128i32(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareGreaterThan(In.V128i32(11), In.V128i32(18)));
        Check.Result(1395, "Avx512F.VL.CompareGreaterThan(Vector128<int>, Vector128<int>)", hash);
    }

    private static void M1396()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareGreaterThan(In.V128u32(0), In.V128u32(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareGreaterThan(In.V128u32(11), In.V128u32(18)));
        Check.Result(1396, "Avx512F.VL.CompareGreaterThan(Vector128<uint>, Vector128<uint>)", hash);
    }

    private static void M1397()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareGreaterThan(In.V128i64(0), In.V128i64(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareGreaterThan(In.V128i64(11), In.V128i64(18)));
        Check.Result(1397, "Avx512F.VL.CompareGreaterThan(Vector128<long>, Vector128<long>)", hash);
    }

    private static void M1398()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareGreaterThan(In.V128u64(0), In.V128u64(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareGreaterThan(In.V128u64(11), In.V128u64(18)));
        Check.Result(1398, "Avx512F.VL.CompareGreaterThan(Vector128<ulong>, Vector128<ulong>)", hash);
    }

    private static void M1399()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareGreaterThanOrEqual(In.V128i32(0), In.V128i32(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareGreaterThanOrEqual(In.V128i32(11), In.V128i32(18)));
        Check.Result(1399, "Avx512F.VL.CompareGreaterThanOrEqual(Vector128<int>, Vector128<int>)", hash);
    }

    private static void M1400()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareGreaterThanOrEqual(In.V128u32(0), In.V128u32(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareGreaterThanOrEqual(In.V128u32(11), In.V128u32(18)));
        Check.Result(1400, "Avx512F.VL.CompareGreaterThanOrEqual(Vector128<uint>, Vector128<uint>)", hash);
    }

    private static void M1401()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareGreaterThanOrEqual(In.V128i64(0), In.V128i64(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareGreaterThanOrEqual(In.V128i64(11), In.V128i64(18)));
        Check.Result(1401, "Avx512F.VL.CompareGreaterThanOrEqual(Vector128<long>, Vector128<long>)", hash);
    }

    private static void M1402()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareGreaterThanOrEqual(In.V128u64(0), In.V128u64(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareGreaterThanOrEqual(In.V128u64(11), In.V128u64(18)));
        Check.Result(1402, "Avx512F.VL.CompareGreaterThanOrEqual(Vector128<ulong>, Vector128<ulong>)", hash);
    }

    private static void M1403()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareLessThan(In.V128i32(0), In.V128i32(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareLessThan(In.V128i32(11), In.V128i32(18)));
        Check.Result(1403, "Avx512F.VL.CompareLessThan(Vector128<int>, Vector128<int>)", hash);
    }

    private static void M1404()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareLessThan(In.V128u32(0), In.V128u32(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareLessThan(In.V128u32(11), In.V128u32(18)));
        Check.Result(1404, "Avx512F.VL.CompareLessThan(Vector128<uint>, Vector128<uint>)", hash);
    }

    private static void M1405()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareLessThan(In.V128i64(0), In.V128i64(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareLessThan(In.V128i64(11), In.V128i64(18)));
        Check.Result(1405, "Avx512F.VL.CompareLessThan(Vector128<long>, Vector128<long>)", hash);
    }

    private static void M1406()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareLessThan(In.V128u64(0), In.V128u64(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareLessThan(In.V128u64(11), In.V128u64(18)));
        Check.Result(1406, "Avx512F.VL.CompareLessThan(Vector128<ulong>, Vector128<ulong>)", hash);
    }

    private static void M1407()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareLessThanOrEqual(In.V128i32(0), In.V128i32(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareLessThanOrEqual(In.V128i32(11), In.V128i32(18)));
        Check.Result(1407, "Avx512F.VL.CompareLessThanOrEqual(Vector128<int>, Vector128<int>)", hash);
    }

    private static void M1408()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareLessThanOrEqual(In.V128u32(0), In.V128u32(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareLessThanOrEqual(In.V128u32(11), In.V128u32(18)));
        Check.Result(1408, "Avx512F.VL.CompareLessThanOrEqual(Vector128<uint>, Vector128<uint>)", hash);
    }

    private static void M1409()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareLessThanOrEqual(In.V128i64(0), In.V128i64(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareLessThanOrEqual(In.V128i64(11), In.V128i64(18)));
        Check.Result(1409, "Avx512F.VL.CompareLessThanOrEqual(Vector128<long>, Vector128<long>)", hash);
    }

    private static void M1410()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareLessThanOrEqual(In.V128u64(0), In.V128u64(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareLessThanOrEqual(In.V128u64(11), In.V128u64(18)));
        Check.Result(1410, "Avx512F.VL.CompareLessThanOrEqual(Vector128<ulong>, Vector128<ulong>)", hash);
    }

    private static void M1411()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareNotEqual(In.V128i32(0), In.V128i32(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareNotEqual(In.V128i32(11), In.V128i32(18)));
        Check.Result(1411, "Avx512F.VL.CompareNotEqual(Vector128<int>, Vector128<int>)", hash);
    }

    private static void M1412()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareNotEqual(In.V128u32(0), In.V128u32(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareNotEqual(In.V128u32(11), In.V128u32(18)));
        Check.Result(1412, "Avx512F.VL.CompareNotEqual(Vector128<uint>, Vector128<uint>)", hash);
    }

    private static void M1413()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareNotEqual(In.V128i64(0), In.V128i64(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareNotEqual(In.V128i64(11), In.V128i64(18)));
        Check.Result(1413, "Avx512F.VL.CompareNotEqual(Vector128<long>, Vector128<long>)", hash);
    }

    private static void M1414()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareNotEqual(In.V128u64(0), In.V128u64(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareNotEqual(In.V128u64(11), In.V128u64(18)));
        Check.Result(1414, "Avx512F.VL.CompareNotEqual(Vector128<ulong>, Vector128<ulong>)", hash);
    }

    private static void M1415()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128Single(In.V128u32(0)));
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128Single(In.V128u32(11)));
        Check.Result(1415, "Avx512F.VL.ConvertToVector128Single(Vector128<uint>)", hash);
    }

    private static void M1416()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128UInt32(In.V128f32(0)));
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128UInt32(In.V128f32(11)));
        Check.Result(1416, "Avx512F.VL.ConvertToVector128UInt32(Vector128<float>)", hash);
    }

    private static void M1417()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128UInt32WithTruncation(In.V128f32(0)));
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128UInt32WithTruncation(In.V128f32(11)));
        Check.Result(1417, "Avx512F.VL.ConvertToVector128UInt32WithTruncation(Vector128<float>)", hash);
    }

    private static void M1418()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128Double(In.V128u32(0)));
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128Double(In.V128u32(11)));
        Check.Result(1418, "Avx512F.VL.ConvertToVector128Double(Vector128<uint>)", hash);
    }

    private static void M1419()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.PermuteVar4x32x2(In.V128i32(0), In.V128i32(7), In.V128i32(14)));
        hash = Hash.Add(hash, Avx512F.VL.PermuteVar4x32x2(In.V128i32(11), In.V128i32(18), In.V128i32(25)));
        Check.Result(1419, "Avx512F.VL.PermuteVar4x32x2(Vector128<int>, Vector128<int>, Vector128<int>)", hash);
    }

    private static void M1420()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.PermuteVar4x32x2(In.V128u32(0), In.V128u32(7), In.V128u32(14)));
        hash = Hash.Add(hash, Avx512F.VL.PermuteVar4x32x2(In.V128u32(11), In.V128u32(18), In.V128u32(25)));
        Check.Result(1420, "Avx512F.VL.PermuteVar4x32x2(Vector128<uint>, Vector128<uint>, Vector128<uint>)", hash);
    }

    private static void M1421()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.PermuteVar2x64x2(In.V128i64(0), In.V128i64(7), In.V128i64(14)));
        hash = Hash.Add(hash, Avx512F.VL.PermuteVar2x64x2(In.V128i64(11), In.V128i64(18), In.V128i64(25)));
        Check.Result(1421, "Avx512F.VL.PermuteVar2x64x2(Vector128<long>, Vector128<long>, Vector128<long>)", hash);
    }

    private static void M1422()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.PermuteVar2x64x2(In.V128u64(0), In.V128u64(7), In.V128u64(14)));
        hash = Hash.Add(hash, Avx512F.VL.PermuteVar2x64x2(In.V128u64(11), In.V128u64(18), In.V128u64(25)));
        Check.Result(1422, "Avx512F.VL.PermuteVar2x64x2(Vector128<ulong>, Vector128<ulong>, Vector128<ulong>)", hash);
    }

    private static void M1423()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.PermuteVar4x64(In.V256i64(0), In.V256i64(7)));
        hash = Hash.Add(hash, Avx512F.VL.PermuteVar4x64(In.V256i64(11), In.V256i64(18)));
        Check.Result(1423, "Avx512F.VL.PermuteVar4x64(Vector256<long>, Vector256<long>)", hash);
    }

    private static void M1424()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.PermuteVar4x64(In.V256u64(0), In.V256u64(7)));
        hash = Hash.Add(hash, Avx512F.VL.PermuteVar4x64(In.V256u64(11), In.V256u64(18)));
        Check.Result(1424, "Avx512F.VL.PermuteVar4x64(Vector256<ulong>, Vector256<ulong>)", hash);
    }

    private static void M1425()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.PermuteVar4x64(In.V256f64(0), In.V256i64(7)));
        hash = Hash.Add(hash, Avx512F.VL.PermuteVar4x64(In.V256f64(11), In.V256i64(18)));
        Check.Result(1425, "Avx512F.VL.PermuteVar4x64(Vector256<double>, Vector256<long>)", hash);
    }

    private static void M1426()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.Scale(In.V256f32(0), In.V256f32(7)));
        hash = Hash.Add(hash, Avx512F.VL.Scale(In.V256f32(11), In.V256f32(18)));
        Check.Result(1426, "Avx512F.VL.Scale(Vector256<float>, Vector256<float>)", hash);
    }

    private static void M1427()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.Reciprocal14(In.V256f32(0)));
        hash = Hash.Add(hash, Avx512F.VL.Reciprocal14(In.V256f32(11)));
        Check.Result(1427, "Avx512F.VL.Reciprocal14(Vector256<float>)", hash);
    }

    private static void M1428()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ReciprocalSqrt14(In.V256f32(0)));
        hash = Hash.Add(hash, Avx512F.VL.ReciprocalSqrt14(In.V256f32(11)));
        Check.Result(1428, "Avx512F.VL.ReciprocalSqrt14(Vector256<float>)", hash);
    }

    private static void M1429()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.GetExponent(In.V256f32(0)));
        hash = Hash.Add(hash, Avx512F.VL.GetExponent(In.V256f32(11)));
        Check.Result(1429, "Avx512F.VL.GetExponent(Vector256<float>)", hash);
    }

    private static void M1430()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.RoundScale(In.V256f32(0), 178));
        hash = Hash.Add(hash, Avx512F.VL.RoundScale(In.V256f32(11), 79));
        Check.Result(1430, "Avx512F.VL.RoundScale(Vector256<float>, byte)", hash);
    }

    private static void M1431()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.Scale(In.V256f64(0), In.V256f64(7)));
        hash = Hash.Add(hash, Avx512F.VL.Scale(In.V256f64(11), In.V256f64(18)));
        Check.Result(1431, "Avx512F.VL.Scale(Vector256<double>, Vector256<double>)", hash);
    }

    private static void M1432()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.Reciprocal14(In.V256f64(0)));
        hash = Hash.Add(hash, Avx512F.VL.Reciprocal14(In.V256f64(11)));
        Check.Result(1432, "Avx512F.VL.Reciprocal14(Vector256<double>)", hash);
    }

    private static void M1433()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ReciprocalSqrt14(In.V256f64(0)));
        hash = Hash.Add(hash, Avx512F.VL.ReciprocalSqrt14(In.V256f64(11)));
        Check.Result(1433, "Avx512F.VL.ReciprocalSqrt14(Vector256<double>)", hash);
    }

    private static void M1434()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.GetExponent(In.V256f64(0)));
        hash = Hash.Add(hash, Avx512F.VL.GetExponent(In.V256f64(11)));
        Check.Result(1434, "Avx512F.VL.GetExponent(Vector256<double>)", hash);
    }

    private static void M1435()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.RoundScale(In.V256f64(0), 178));
        hash = Hash.Add(hash, Avx512F.VL.RoundScale(In.V256f64(11), 79));
        Check.Result(1435, "Avx512F.VL.RoundScale(Vector256<double>, byte)", hash);
    }

    private static void M1436()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.AlignRight32(In.V256i32(0), In.V256i32(7), 3));
        hash = Hash.Add(hash, Avx512F.VL.AlignRight32(In.V256i32(11), In.V256i32(18), 5));
        Check.Result(1436, "Avx512F.VL.AlignRight32(Vector256<int>, Vector256<int>, byte)", hash);
    }

    private static void M1437()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.AlignRight32(In.V256u32(0), In.V256u32(7), 3));
        hash = Hash.Add(hash, Avx512F.VL.AlignRight32(In.V256u32(11), In.V256u32(18), 5));
        Check.Result(1437, "Avx512F.VL.AlignRight32(Vector256<uint>, Vector256<uint>, byte)", hash);
    }

    private static void M1438()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.AlignRight64(In.V256i64(0), In.V256i64(7), 3));
        hash = Hash.Add(hash, Avx512F.VL.AlignRight64(In.V256i64(11), In.V256i64(18), 5));
        Check.Result(1438, "Avx512F.VL.AlignRight64(Vector256<long>, Vector256<long>, byte)", hash);
    }

    private static void M1439()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.AlignRight64(In.V256u64(0), In.V256u64(7), 3));
        hash = Hash.Add(hash, Avx512F.VL.AlignRight64(In.V256u64(11), In.V256u64(18), 5));
        Check.Result(1439, "Avx512F.VL.AlignRight64(Vector256<ulong>, Vector256<ulong>, byte)", hash);
    }

    private static void M1440()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.PermuteVar8x32x2(In.V256f32(0), In.V256i32(7), In.V256f32(14)));
        hash = Hash.Add(hash, Avx512F.VL.PermuteVar8x32x2(In.V256f32(11), In.V256i32(18), In.V256f32(25)));
        Check.Result(1440, "Avx512F.VL.PermuteVar8x32x2(Vector256<float>, Vector256<int>, Vector256<float>)", hash);
    }

    private static void M1441()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.PermuteVar4x64x2(In.V256f64(0), In.V256i64(7), In.V256f64(14)));
        hash = Hash.Add(hash, Avx512F.VL.PermuteVar4x64x2(In.V256f64(11), In.V256i64(18), In.V256f64(25)));
        Check.Result(1441, "Avx512F.VL.PermuteVar4x64x2(Vector256<double>, Vector256<long>, Vector256<double>)", hash);
    }

    private static void M1442()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128UInt32(In.V256f64(0)));
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128UInt32(In.V256f64(11)));
        Check.Result(1442, "Avx512F.VL.ConvertToVector128UInt32(Vector256<double>)", hash);
    }

    private static void M1443()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128UInt32WithTruncation(In.V256f64(0)));
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128UInt32WithTruncation(In.V256f64(11)));
        Check.Result(1443, "Avx512F.VL.ConvertToVector128UInt32WithTruncation(Vector256<double>)", hash);
    }

    private static void M1444()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128Byte(In.V256i32(0)));
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128Byte(In.V256i32(11)));
        Check.Result(1444, "Avx512F.VL.ConvertToVector128Byte(Vector256<int>)", hash);
    }

    private static void M1445()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128Byte(In.V256u32(0)));
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128Byte(In.V256u32(11)));
        Check.Result(1445, "Avx512F.VL.ConvertToVector128Byte(Vector256<uint>)", hash);
    }

    private static void M1446()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128SByte(In.V256i32(0)));
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128SByte(In.V256i32(11)));
        Check.Result(1446, "Avx512F.VL.ConvertToVector128SByte(Vector256<int>)", hash);
    }

    private static void M1447()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128ByteWithSaturation(In.V256u32(0)));
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128ByteWithSaturation(In.V256u32(11)));
        Check.Result(1447, "Avx512F.VL.ConvertToVector128ByteWithSaturation(Vector256<uint>)", hash);
    }

    private static void M1448()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128SByteWithSaturation(In.V256i32(0)));
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128SByteWithSaturation(In.V256i32(11)));
        Check.Result(1448, "Avx512F.VL.ConvertToVector128SByteWithSaturation(Vector256<int>)", hash);
    }

    private static void M1449()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128UInt16(In.V256u32(0)));
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128UInt16(In.V256u32(11)));
        Check.Result(1449, "Avx512F.VL.ConvertToVector128UInt16(Vector256<uint>)", hash);
    }

    private static void M1450()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128Int16(In.V256i32(0)));
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128Int16(In.V256i32(11)));
        Check.Result(1450, "Avx512F.VL.ConvertToVector128Int16(Vector256<int>)", hash);
    }

    private static void M1451()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128UInt16WithSaturation(In.V256u32(0)));
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128UInt16WithSaturation(In.V256u32(11)));
        Check.Result(1451, "Avx512F.VL.ConvertToVector128UInt16WithSaturation(Vector256<uint>)", hash);
    }

    private static void M1452()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128Int16WithSaturation(In.V256i32(0)));
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128Int16WithSaturation(In.V256i32(11)));
        Check.Result(1452, "Avx512F.VL.ConvertToVector128Int16WithSaturation(Vector256<int>)", hash);
    }

    private static void M1453()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128Byte(In.V256i64(0)));
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128Byte(In.V256i64(11)));
        Check.Result(1453, "Avx512F.VL.ConvertToVector128Byte(Vector256<long>)", hash);
    }

    private static void M1454()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128Byte(In.V256u64(0)));
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128Byte(In.V256u64(11)));
        Check.Result(1454, "Avx512F.VL.ConvertToVector128Byte(Vector256<ulong>)", hash);
    }

    private static void M1455()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128SByte(In.V256i64(0)));
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128SByte(In.V256i64(11)));
        Check.Result(1455, "Avx512F.VL.ConvertToVector128SByte(Vector256<long>)", hash);
    }

    private static void M1456()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128ByteWithSaturation(In.V256u64(0)));
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128ByteWithSaturation(In.V256u64(11)));
        Check.Result(1456, "Avx512F.VL.ConvertToVector128ByteWithSaturation(Vector256<ulong>)", hash);
    }

    private static void M1457()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128SByteWithSaturation(In.V256i64(0)));
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128SByteWithSaturation(In.V256i64(11)));
        Check.Result(1457, "Avx512F.VL.ConvertToVector128SByteWithSaturation(Vector256<long>)", hash);
    }

    private static void M1458()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128UInt16(In.V256u64(0)));
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128UInt16(In.V256u64(11)));
        Check.Result(1458, "Avx512F.VL.ConvertToVector128UInt16(Vector256<ulong>)", hash);
    }

    private static void M1459()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128Int16(In.V256i64(0)));
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128Int16(In.V256i64(11)));
        Check.Result(1459, "Avx512F.VL.ConvertToVector128Int16(Vector256<long>)", hash);
    }

    private static void M1460()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128UInt16WithSaturation(In.V256u64(0)));
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128UInt16WithSaturation(In.V256u64(11)));
        Check.Result(1460, "Avx512F.VL.ConvertToVector128UInt16WithSaturation(Vector256<ulong>)", hash);
    }

    private static void M1461()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128Int16WithSaturation(In.V256i64(0)));
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128Int16WithSaturation(In.V256i64(11)));
        Check.Result(1461, "Avx512F.VL.ConvertToVector128Int16WithSaturation(Vector256<long>)", hash);
    }

    private static void M1462()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128UInt32(In.V256u64(0)));
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128UInt32(In.V256u64(11)));
        Check.Result(1462, "Avx512F.VL.ConvertToVector128UInt32(Vector256<ulong>)", hash);
    }

    private static void M1463()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128Int32(In.V256i64(0)));
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128Int32(In.V256i64(11)));
        Check.Result(1463, "Avx512F.VL.ConvertToVector128Int32(Vector256<long>)", hash);
    }

    private static void M1464()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128UInt32WithSaturation(In.V256u64(0)));
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128UInt32WithSaturation(In.V256u64(11)));
        Check.Result(1464, "Avx512F.VL.ConvertToVector128UInt32WithSaturation(Vector256<ulong>)", hash);
    }

    private static void M1465()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128Int32WithSaturation(In.V256i64(0)));
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128Int32WithSaturation(In.V256i64(11)));
        Check.Result(1465, "Avx512F.VL.ConvertToVector128Int32WithSaturation(Vector256<long>)", hash);
    }

    private static void M1466()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.Scale(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Avx512F.VL.Scale(In.V128f32(11), In.V128f32(18)));
        Check.Result(1466, "Avx512F.VL.Scale(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1467()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.Reciprocal14(In.V128f32(0)));
        hash = Hash.Add(hash, Avx512F.VL.Reciprocal14(In.V128f32(11)));
        Check.Result(1467, "Avx512F.VL.Reciprocal14(Vector128<float>)", hash);
    }

    private static void M1468()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ReciprocalSqrt14(In.V128f32(0)));
        hash = Hash.Add(hash, Avx512F.VL.ReciprocalSqrt14(In.V128f32(11)));
        Check.Result(1468, "Avx512F.VL.ReciprocalSqrt14(Vector128<float>)", hash);
    }

    private static void M1469()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.GetExponent(In.V128f32(0)));
        hash = Hash.Add(hash, Avx512F.VL.GetExponent(In.V128f32(11)));
        Check.Result(1469, "Avx512F.VL.GetExponent(Vector128<float>)", hash);
    }

    private static void M1470()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.RoundScale(In.V128f32(0), 178));
        hash = Hash.Add(hash, Avx512F.VL.RoundScale(In.V128f32(11), 79));
        Check.Result(1470, "Avx512F.VL.RoundScale(Vector128<float>, byte)", hash);
    }

    private static void M1471()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.Scale(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Avx512F.VL.Scale(In.V128f64(11), In.V128f64(18)));
        Check.Result(1471, "Avx512F.VL.Scale(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1472()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.Reciprocal14(In.V128f64(0)));
        hash = Hash.Add(hash, Avx512F.VL.Reciprocal14(In.V128f64(11)));
        Check.Result(1472, "Avx512F.VL.Reciprocal14(Vector128<double>)", hash);
    }

    private static void M1473()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ReciprocalSqrt14(In.V128f64(0)));
        hash = Hash.Add(hash, Avx512F.VL.ReciprocalSqrt14(In.V128f64(11)));
        Check.Result(1473, "Avx512F.VL.ReciprocalSqrt14(Vector128<double>)", hash);
    }

    private static void M1474()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.GetExponent(In.V128f64(0)));
        hash = Hash.Add(hash, Avx512F.VL.GetExponent(In.V128f64(11)));
        Check.Result(1474, "Avx512F.VL.GetExponent(Vector128<double>)", hash);
    }

    private static void M1475()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.RoundScale(In.V128f64(0), 178));
        hash = Hash.Add(hash, Avx512F.VL.RoundScale(In.V128f64(11), 79));
        Check.Result(1475, "Avx512F.VL.RoundScale(Vector128<double>, byte)", hash);
    }

    private static void M1476()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.AlignRight32(In.V128i32(0), In.V128i32(7), 3));
        hash = Hash.Add(hash, Avx512F.VL.AlignRight32(In.V128i32(11), In.V128i32(18), 5));
        Check.Result(1476, "Avx512F.VL.AlignRight32(Vector128<int>, Vector128<int>, byte)", hash);
    }

    private static void M1477()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.AlignRight32(In.V128u32(0), In.V128u32(7), 3));
        hash = Hash.Add(hash, Avx512F.VL.AlignRight32(In.V128u32(11), In.V128u32(18), 5));
        Check.Result(1477, "Avx512F.VL.AlignRight32(Vector128<uint>, Vector128<uint>, byte)", hash);
    }

    private static void M1478()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.AlignRight64(In.V128i64(0), In.V128i64(7), 3));
        hash = Hash.Add(hash, Avx512F.VL.AlignRight64(In.V128i64(11), In.V128i64(18), 5));
        Check.Result(1478, "Avx512F.VL.AlignRight64(Vector128<long>, Vector128<long>, byte)", hash);
    }

    private static void M1479()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.AlignRight64(In.V128u64(0), In.V128u64(7), 3));
        hash = Hash.Add(hash, Avx512F.VL.AlignRight64(In.V128u64(11), In.V128u64(18), 5));
        Check.Result(1479, "Avx512F.VL.AlignRight64(Vector128<ulong>, Vector128<ulong>, byte)", hash);
    }

    private static void M1480()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.PermuteVar4x32x2(In.V128f32(0), In.V128i32(7), In.V128f32(14)));
        hash = Hash.Add(hash, Avx512F.VL.PermuteVar4x32x2(In.V128f32(11), In.V128i32(18), In.V128f32(25)));
        Check.Result(1480, "Avx512F.VL.PermuteVar4x32x2(Vector128<float>, Vector128<int>, Vector128<float>)", hash);
    }

    private static void M1481()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.PermuteVar2x64x2(In.V128f64(0), In.V128i64(7), In.V128f64(14)));
        hash = Hash.Add(hash, Avx512F.VL.PermuteVar2x64x2(In.V128f64(11), In.V128i64(18), In.V128f64(25)));
        Check.Result(1481, "Avx512F.VL.PermuteVar2x64x2(Vector128<double>, Vector128<long>, Vector128<double>)", hash);
    }

    private static void M1482()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128UInt32(In.V128f64(0)));
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128UInt32(In.V128f64(11)));
        Check.Result(1482, "Avx512F.VL.ConvertToVector128UInt32(Vector128<double>)", hash);
    }

    private static void M1483()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128UInt32WithTruncation(In.V128f64(0)));
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128UInt32WithTruncation(In.V128f64(11)));
        Check.Result(1483, "Avx512F.VL.ConvertToVector128UInt32WithTruncation(Vector128<double>)", hash);
    }

    private static void M1484()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128Byte(In.V128i32(0)));
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128Byte(In.V128i32(11)));
        Check.Result(1484, "Avx512F.VL.ConvertToVector128Byte(Vector128<int>)", hash);
    }

    private static void M1485()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128Byte(In.V128u32(0)));
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128Byte(In.V128u32(11)));
        Check.Result(1485, "Avx512F.VL.ConvertToVector128Byte(Vector128<uint>)", hash);
    }

    private static void M1486()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128SByte(In.V128i32(0)));
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128SByte(In.V128i32(11)));
        Check.Result(1486, "Avx512F.VL.ConvertToVector128SByte(Vector128<int>)", hash);
    }

    private static void M1487()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128ByteWithSaturation(In.V128u32(0)));
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128ByteWithSaturation(In.V128u32(11)));
        Check.Result(1487, "Avx512F.VL.ConvertToVector128ByteWithSaturation(Vector128<uint>)", hash);
    }

    private static void M1488()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128SByteWithSaturation(In.V128i32(0)));
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128SByteWithSaturation(In.V128i32(11)));
        Check.Result(1488, "Avx512F.VL.ConvertToVector128SByteWithSaturation(Vector128<int>)", hash);
    }

    private static void M1489()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128UInt16(In.V128u32(0)));
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128UInt16(In.V128u32(11)));
        Check.Result(1489, "Avx512F.VL.ConvertToVector128UInt16(Vector128<uint>)", hash);
    }

    private static void M1490()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128Int16(In.V128i32(0)));
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128Int16(In.V128i32(11)));
        Check.Result(1490, "Avx512F.VL.ConvertToVector128Int16(Vector128<int>)", hash);
    }

    private static void M1491()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128UInt16WithSaturation(In.V128u32(0)));
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128UInt16WithSaturation(In.V128u32(11)));
        Check.Result(1491, "Avx512F.VL.ConvertToVector128UInt16WithSaturation(Vector128<uint>)", hash);
    }

    private static void M1492()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128Int16WithSaturation(In.V128i32(0)));
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128Int16WithSaturation(In.V128i32(11)));
        Check.Result(1492, "Avx512F.VL.ConvertToVector128Int16WithSaturation(Vector128<int>)", hash);
    }

    private static void M1493()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128Byte(In.V128i64(0)));
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128Byte(In.V128i64(11)));
        Check.Result(1493, "Avx512F.VL.ConvertToVector128Byte(Vector128<long>)", hash);
    }

    private static void M1494()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128Byte(In.V128u64(0)));
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128Byte(In.V128u64(11)));
        Check.Result(1494, "Avx512F.VL.ConvertToVector128Byte(Vector128<ulong>)", hash);
    }

    private static void M1495()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128SByte(In.V128i64(0)));
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128SByte(In.V128i64(11)));
        Check.Result(1495, "Avx512F.VL.ConvertToVector128SByte(Vector128<long>)", hash);
    }

    private static void M1496()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128ByteWithSaturation(In.V128u64(0)));
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128ByteWithSaturation(In.V128u64(11)));
        Check.Result(1496, "Avx512F.VL.ConvertToVector128ByteWithSaturation(Vector128<ulong>)", hash);
    }

    private static void M1497()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128SByteWithSaturation(In.V128i64(0)));
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128SByteWithSaturation(In.V128i64(11)));
        Check.Result(1497, "Avx512F.VL.ConvertToVector128SByteWithSaturation(Vector128<long>)", hash);
    }

    private static void M1498()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128UInt16(In.V128u64(0)));
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128UInt16(In.V128u64(11)));
        Check.Result(1498, "Avx512F.VL.ConvertToVector128UInt16(Vector128<ulong>)", hash);
    }

    private static void M1499()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128Int16(In.V128i64(0)));
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128Int16(In.V128i64(11)));
        Check.Result(1499, "Avx512F.VL.ConvertToVector128Int16(Vector128<long>)", hash);
    }

    private static void M1500()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128UInt16WithSaturation(In.V128u64(0)));
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128UInt16WithSaturation(In.V128u64(11)));
        Check.Result(1500, "Avx512F.VL.ConvertToVector128UInt16WithSaturation(Vector128<ulong>)", hash);
    }

    private static void M1501()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128Int16WithSaturation(In.V128i64(0)));
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128Int16WithSaturation(In.V128i64(11)));
        Check.Result(1501, "Avx512F.VL.ConvertToVector128Int16WithSaturation(Vector128<long>)", hash);
    }

    private static void M1502()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128UInt32(In.V128u64(0)));
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128UInt32(In.V128u64(11)));
        Check.Result(1502, "Avx512F.VL.ConvertToVector128UInt32(Vector128<ulong>)", hash);
    }

    private static void M1503()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128Int32(In.V128i64(0)));
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128Int32(In.V128i64(11)));
        Check.Result(1503, "Avx512F.VL.ConvertToVector128Int32(Vector128<long>)", hash);
    }

    private static void M1504()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128UInt32WithSaturation(In.V128u64(0)));
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128UInt32WithSaturation(In.V128u64(11)));
        Check.Result(1504, "Avx512F.VL.ConvertToVector128UInt32WithSaturation(Vector128<ulong>)", hash);
    }

    private static void M1505()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128Int32WithSaturation(In.V128i64(0)));
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128Int32WithSaturation(In.V128i64(11)));
        Check.Result(1505, "Avx512F.VL.ConvertToVector128Int32WithSaturation(Vector128<long>)", hash);
    }

    private static void M1506()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.Shuffle2x128(In.V256i32(0), In.V256i32(7), 3));
        hash = Hash.Add(hash, Avx512F.VL.Shuffle2x128(In.V256i32(11), In.V256i32(18), 1));
        Check.Result(1506, "Avx512F.VL.Shuffle2x128(Vector256<int>, Vector256<int>, byte)", hash);
    }

    private static void M1507()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.Shuffle2x128(In.V256u32(0), In.V256u32(7), 3));
        hash = Hash.Add(hash, Avx512F.VL.Shuffle2x128(In.V256u32(11), In.V256u32(18), 1));
        Check.Result(1507, "Avx512F.VL.Shuffle2x128(Vector256<uint>, Vector256<uint>, byte)", hash);
    }

    private static void M1508()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.Shuffle2x128(In.V256i64(0), In.V256i64(7), 3));
        hash = Hash.Add(hash, Avx512F.VL.Shuffle2x128(In.V256i64(11), In.V256i64(18), 1));
        Check.Result(1508, "Avx512F.VL.Shuffle2x128(Vector256<long>, Vector256<long>, byte)", hash);
    }

    private static void M1509()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.Shuffle2x128(In.V256u64(0), In.V256u64(7), 3));
        hash = Hash.Add(hash, Avx512F.VL.Shuffle2x128(In.V256u64(11), In.V256u64(18), 1));
        Check.Result(1509, "Avx512F.VL.Shuffle2x128(Vector256<ulong>, Vector256<ulong>, byte)", hash);
    }

    private static void M1510()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.Shuffle2x128(In.V256f32(0), In.V256f32(7), 3));
        hash = Hash.Add(hash, Avx512F.VL.Shuffle2x128(In.V256f32(11), In.V256f32(18), 1));
        Check.Result(1510, "Avx512F.VL.Shuffle2x128(Vector256<float>, Vector256<float>, byte)", hash);
    }

    private static void M1511()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.Shuffle2x128(In.V256f64(0), In.V256f64(7), 3));
        hash = Hash.Add(hash, Avx512F.VL.Shuffle2x128(In.V256f64(11), In.V256f64(18), 1));
        Check.Result(1511, "Avx512F.VL.Shuffle2x128(Vector256<double>, Vector256<double>, byte)", hash);
    }

    private static void M1512()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.BlendVariable(In.V128f64(0), In.V128f64(7), In.V128f64(14)));
        hash = Hash.Add(hash, Avx512F.VL.BlendVariable(In.V128f64(11), In.V128f64(18), In.V128f64(25)));
        Check.Result(1512, "Avx512F.VL.BlendVariable(Vector128<double>, Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1513()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.BlendVariable(In.V128i32(0), In.V128i32(7), In.V128i32(14)));
        hash = Hash.Add(hash, Avx512F.VL.BlendVariable(In.V128i32(11), In.V128i32(18), In.V128i32(25)));
        Check.Result(1513, "Avx512F.VL.BlendVariable(Vector128<int>, Vector128<int>, Vector128<int>)", hash);
    }

    private static void M1514()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.BlendVariable(In.V128i64(0), In.V128i64(7), In.V128i64(14)));
        hash = Hash.Add(hash, Avx512F.VL.BlendVariable(In.V128i64(11), In.V128i64(18), In.V128i64(25)));
        Check.Result(1514, "Avx512F.VL.BlendVariable(Vector128<long>, Vector128<long>, Vector128<long>)", hash);
    }

    private static void M1515()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.BlendVariable(In.V128f32(0), In.V128f32(7), In.V128f32(14)));
        hash = Hash.Add(hash, Avx512F.VL.BlendVariable(In.V128f32(11), In.V128f32(18), In.V128f32(25)));
        Check.Result(1515, "Avx512F.VL.BlendVariable(Vector128<float>, Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1516()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.BlendVariable(In.V128u32(0), In.V128u32(7), In.V128u32(14)));
        hash = Hash.Add(hash, Avx512F.VL.BlendVariable(In.V128u32(11), In.V128u32(18), In.V128u32(25)));
        Check.Result(1516, "Avx512F.VL.BlendVariable(Vector128<uint>, Vector128<uint>, Vector128<uint>)", hash);
    }

    private static void M1517()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.BlendVariable(In.V128u64(0), In.V128u64(7), In.V128u64(14)));
        hash = Hash.Add(hash, Avx512F.VL.BlendVariable(In.V128u64(11), In.V128u64(18), In.V128u64(25)));
        Check.Result(1517, "Avx512F.VL.BlendVariable(Vector128<ulong>, Vector128<ulong>, Vector128<ulong>)", hash);
    }

    private static void M1518()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.BlendVariable(In.V256f64(0), In.V256f64(7), In.V256f64(14)));
        hash = Hash.Add(hash, Avx512F.VL.BlendVariable(In.V256f64(11), In.V256f64(18), In.V256f64(25)));
        Check.Result(1518, "Avx512F.VL.BlendVariable(Vector256<double>, Vector256<double>, Vector256<double>)", hash);
    }

    private static void M1519()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.BlendVariable(In.V256i32(0), In.V256i32(7), In.V256i32(14)));
        hash = Hash.Add(hash, Avx512F.VL.BlendVariable(In.V256i32(11), In.V256i32(18), In.V256i32(25)));
        Check.Result(1519, "Avx512F.VL.BlendVariable(Vector256<int>, Vector256<int>, Vector256<int>)", hash);
    }

    private static void M1520()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.BlendVariable(In.V256i64(0), In.V256i64(7), In.V256i64(14)));
        hash = Hash.Add(hash, Avx512F.VL.BlendVariable(In.V256i64(11), In.V256i64(18), In.V256i64(25)));
        Check.Result(1520, "Avx512F.VL.BlendVariable(Vector256<long>, Vector256<long>, Vector256<long>)", hash);
    }

    private static void M1521()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.BlendVariable(In.V256f32(0), In.V256f32(7), In.V256f32(14)));
        hash = Hash.Add(hash, Avx512F.VL.BlendVariable(In.V256f32(11), In.V256f32(18), In.V256f32(25)));
        Check.Result(1521, "Avx512F.VL.BlendVariable(Vector256<float>, Vector256<float>, Vector256<float>)", hash);
    }

    private static void M1522()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.BlendVariable(In.V256u32(0), In.V256u32(7), In.V256u32(14)));
        hash = Hash.Add(hash, Avx512F.VL.BlendVariable(In.V256u32(11), In.V256u32(18), In.V256u32(25)));
        Check.Result(1522, "Avx512F.VL.BlendVariable(Vector256<uint>, Vector256<uint>, Vector256<uint>)", hash);
    }

    private static void M1523()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.BlendVariable(In.V256u64(0), In.V256u64(7), In.V256u64(14)));
        hash = Hash.Add(hash, Avx512F.VL.BlendVariable(In.V256u64(11), In.V256u64(18), In.V256u64(25)));
        Check.Result(1523, "Avx512F.VL.BlendVariable(Vector256<ulong>, Vector256<ulong>, Vector256<ulong>)", hash);
    }

    private static void M1524()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.Compress(In.V128f64(0), In.V128f64(7), In.V128f64(14)));
        hash = Hash.Add(hash, Avx512F.VL.Compress(In.V128f64(11), In.V128f64(18), In.V128f64(25)));
        Check.Result(1524, "Avx512F.VL.Compress(Vector128<double>, Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1525()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.Compress(In.V128i32(0), In.V128i32(7), In.V128i32(14)));
        hash = Hash.Add(hash, Avx512F.VL.Compress(In.V128i32(11), In.V128i32(18), In.V128i32(25)));
        Check.Result(1525, "Avx512F.VL.Compress(Vector128<int>, Vector128<int>, Vector128<int>)", hash);
    }

    private static void M1526()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.Compress(In.V128i64(0), In.V128i64(7), In.V128i64(14)));
        hash = Hash.Add(hash, Avx512F.VL.Compress(In.V128i64(11), In.V128i64(18), In.V128i64(25)));
        Check.Result(1526, "Avx512F.VL.Compress(Vector128<long>, Vector128<long>, Vector128<long>)", hash);
    }

    private static void M1527()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.Compress(In.V128f32(0), In.V128f32(7), In.V128f32(14)));
        hash = Hash.Add(hash, Avx512F.VL.Compress(In.V128f32(11), In.V128f32(18), In.V128f32(25)));
        Check.Result(1527, "Avx512F.VL.Compress(Vector128<float>, Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1528()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.Compress(In.V128u32(0), In.V128u32(7), In.V128u32(14)));
        hash = Hash.Add(hash, Avx512F.VL.Compress(In.V128u32(11), In.V128u32(18), In.V128u32(25)));
        Check.Result(1528, "Avx512F.VL.Compress(Vector128<uint>, Vector128<uint>, Vector128<uint>)", hash);
    }

    private static void M1529()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.Compress(In.V128u64(0), In.V128u64(7), In.V128u64(14)));
        hash = Hash.Add(hash, Avx512F.VL.Compress(In.V128u64(11), In.V128u64(18), In.V128u64(25)));
        Check.Result(1529, "Avx512F.VL.Compress(Vector128<ulong>, Vector128<ulong>, Vector128<ulong>)", hash);
    }

    private static void M1530()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.Compress(In.V256f64(0), In.V256f64(7), In.V256f64(14)));
        hash = Hash.Add(hash, Avx512F.VL.Compress(In.V256f64(11), In.V256f64(18), In.V256f64(25)));
        Check.Result(1530, "Avx512F.VL.Compress(Vector256<double>, Vector256<double>, Vector256<double>)", hash);
    }

    private static void M1531()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.Compress(In.V256i32(0), In.V256i32(7), In.V256i32(14)));
        hash = Hash.Add(hash, Avx512F.VL.Compress(In.V256i32(11), In.V256i32(18), In.V256i32(25)));
        Check.Result(1531, "Avx512F.VL.Compress(Vector256<int>, Vector256<int>, Vector256<int>)", hash);
    }

    private static void M1532()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.Compress(In.V256i64(0), In.V256i64(7), In.V256i64(14)));
        hash = Hash.Add(hash, Avx512F.VL.Compress(In.V256i64(11), In.V256i64(18), In.V256i64(25)));
        Check.Result(1532, "Avx512F.VL.Compress(Vector256<long>, Vector256<long>, Vector256<long>)", hash);
    }

    private static void M1533()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.Compress(In.V256f32(0), In.V256f32(7), In.V256f32(14)));
        hash = Hash.Add(hash, Avx512F.VL.Compress(In.V256f32(11), In.V256f32(18), In.V256f32(25)));
        Check.Result(1533, "Avx512F.VL.Compress(Vector256<float>, Vector256<float>, Vector256<float>)", hash);
    }

    private static void M1534()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.Compress(In.V256u32(0), In.V256u32(7), In.V256u32(14)));
        hash = Hash.Add(hash, Avx512F.VL.Compress(In.V256u32(11), In.V256u32(18), In.V256u32(25)));
        Check.Result(1534, "Avx512F.VL.Compress(Vector256<uint>, Vector256<uint>, Vector256<uint>)", hash);
    }

    private static void M1535()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.Compress(In.V256u64(0), In.V256u64(7), In.V256u64(14)));
        hash = Hash.Add(hash, Avx512F.VL.Compress(In.V256u64(11), In.V256u64(18), In.V256u64(25)));
        Check.Result(1535, "Avx512F.VL.Compress(Vector256<ulong>, Vector256<ulong>, Vector256<ulong>)", hash);
    }

    private static void M1536()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.Expand(In.V128f64(0), In.V128f64(7), In.V128f64(14)));
        hash = Hash.Add(hash, Avx512F.VL.Expand(In.V128f64(11), In.V128f64(18), In.V128f64(25)));
        Check.Result(1536, "Avx512F.VL.Expand(Vector128<double>, Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1537()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.Expand(In.V128i32(0), In.V128i32(7), In.V128i32(14)));
        hash = Hash.Add(hash, Avx512F.VL.Expand(In.V128i32(11), In.V128i32(18), In.V128i32(25)));
        Check.Result(1537, "Avx512F.VL.Expand(Vector128<int>, Vector128<int>, Vector128<int>)", hash);
    }

    private static void M1538()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.Expand(In.V128i64(0), In.V128i64(7), In.V128i64(14)));
        hash = Hash.Add(hash, Avx512F.VL.Expand(In.V128i64(11), In.V128i64(18), In.V128i64(25)));
        Check.Result(1538, "Avx512F.VL.Expand(Vector128<long>, Vector128<long>, Vector128<long>)", hash);
    }

    private static void M1539()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.Expand(In.V128f32(0), In.V128f32(7), In.V128f32(14)));
        hash = Hash.Add(hash, Avx512F.VL.Expand(In.V128f32(11), In.V128f32(18), In.V128f32(25)));
        Check.Result(1539, "Avx512F.VL.Expand(Vector128<float>, Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1540()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.Expand(In.V128u32(0), In.V128u32(7), In.V128u32(14)));
        hash = Hash.Add(hash, Avx512F.VL.Expand(In.V128u32(11), In.V128u32(18), In.V128u32(25)));
        Check.Result(1540, "Avx512F.VL.Expand(Vector128<uint>, Vector128<uint>, Vector128<uint>)", hash);
    }

    private static void M1541()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.Expand(In.V128u64(0), In.V128u64(7), In.V128u64(14)));
        hash = Hash.Add(hash, Avx512F.VL.Expand(In.V128u64(11), In.V128u64(18), In.V128u64(25)));
        Check.Result(1541, "Avx512F.VL.Expand(Vector128<ulong>, Vector128<ulong>, Vector128<ulong>)", hash);
    }

    private static void M1542()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.Expand(In.V256f64(0), In.V256f64(7), In.V256f64(14)));
        hash = Hash.Add(hash, Avx512F.VL.Expand(In.V256f64(11), In.V256f64(18), In.V256f64(25)));
        Check.Result(1542, "Avx512F.VL.Expand(Vector256<double>, Vector256<double>, Vector256<double>)", hash);
    }

    private static void M1543()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.Expand(In.V256i32(0), In.V256i32(7), In.V256i32(14)));
        hash = Hash.Add(hash, Avx512F.VL.Expand(In.V256i32(11), In.V256i32(18), In.V256i32(25)));
        Check.Result(1543, "Avx512F.VL.Expand(Vector256<int>, Vector256<int>, Vector256<int>)", hash);
    }

    private static void M1544()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.Expand(In.V256i64(0), In.V256i64(7), In.V256i64(14)));
        hash = Hash.Add(hash, Avx512F.VL.Expand(In.V256i64(11), In.V256i64(18), In.V256i64(25)));
        Check.Result(1544, "Avx512F.VL.Expand(Vector256<long>, Vector256<long>, Vector256<long>)", hash);
    }

    private static void M1545()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.Expand(In.V256f32(0), In.V256f32(7), In.V256f32(14)));
        hash = Hash.Add(hash, Avx512F.VL.Expand(In.V256f32(11), In.V256f32(18), In.V256f32(25)));
        Check.Result(1545, "Avx512F.VL.Expand(Vector256<float>, Vector256<float>, Vector256<float>)", hash);
    }

    private static void M1546()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.Expand(In.V256u32(0), In.V256u32(7), In.V256u32(14)));
        hash = Hash.Add(hash, Avx512F.VL.Expand(In.V256u32(11), In.V256u32(18), In.V256u32(25)));
        Check.Result(1546, "Avx512F.VL.Expand(Vector256<uint>, Vector256<uint>, Vector256<uint>)", hash);
    }

    private static void M1547()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.Expand(In.V256u64(0), In.V256u64(7), In.V256u64(14)));
        hash = Hash.Add(hash, Avx512F.VL.Expand(In.V256u64(11), In.V256u64(18), In.V256u64(25)));
        Check.Result(1547, "Avx512F.VL.Expand(Vector256<ulong>, Vector256<ulong>, Vector256<ulong>)", hash);
    }

    private static void M1548()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.Compare(In.V128f64(0), In.V128f64(7), FloatComparisonMode.OrderedLessThanSignaling));
        hash = Hash.Add(hash, Avx512F.VL.Compare(In.V128f64(11), In.V128f64(18), FloatComparisonMode.UnorderedNotEqualNonSignaling));
        Check.Result(1548, "Avx512F.VL.Compare(Vector128<double>, Vector128<double>, FloatComparisonMode)", hash);
    }

    private static void M1549()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.Compare(In.V128f32(0), In.V128f32(7), FloatComparisonMode.OrderedLessThanSignaling));
        hash = Hash.Add(hash, Avx512F.VL.Compare(In.V128f32(11), In.V128f32(18), FloatComparisonMode.UnorderedNotEqualNonSignaling));
        Check.Result(1549, "Avx512F.VL.Compare(Vector128<float>, Vector128<float>, FloatComparisonMode)", hash);
    }

    private static void M1550()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.Compare(In.V256f64(0), In.V256f64(7), FloatComparisonMode.OrderedLessThanSignaling));
        hash = Hash.Add(hash, Avx512F.VL.Compare(In.V256f64(11), In.V256f64(18), FloatComparisonMode.UnorderedNotEqualNonSignaling));
        Check.Result(1550, "Avx512F.VL.Compare(Vector256<double>, Vector256<double>, FloatComparisonMode)", hash);
    }

    private static void M1551()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.Compare(In.V256f32(0), In.V256f32(7), FloatComparisonMode.OrderedLessThanSignaling));
        hash = Hash.Add(hash, Avx512F.VL.Compare(In.V256f32(11), In.V256f32(18), FloatComparisonMode.UnorderedNotEqualNonSignaling));
        Check.Result(1551, "Avx512F.VL.Compare(Vector256<float>, Vector256<float>, FloatComparisonMode)", hash);
    }

    private static void M1552()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.Fixup(In.V128f64(0), In.V128f64(7), In.V128i64(14), 180));
        hash = Hash.Add(hash, Avx512F.VL.Fixup(In.V128f64(11), In.V128f64(18), In.V128i64(25), 81));
        Check.Result(1552, "Avx512F.VL.Fixup(Vector128<double>, Vector128<double>, Vector128<long>, byte)", hash);
    }

    private static void M1553()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.Fixup(In.V128f32(0), In.V128f32(7), In.V128i32(14), 180));
        hash = Hash.Add(hash, Avx512F.VL.Fixup(In.V128f32(11), In.V128f32(18), In.V128i32(25), 81));
        Check.Result(1553, "Avx512F.VL.Fixup(Vector128<float>, Vector128<float>, Vector128<int>, byte)", hash);
    }

    private static void M1554()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.Fixup(In.V256f64(0), In.V256f64(7), In.V256i64(14), 180));
        hash = Hash.Add(hash, Avx512F.VL.Fixup(In.V256f64(11), In.V256f64(18), In.V256i64(25), 81));
        Check.Result(1554, "Avx512F.VL.Fixup(Vector256<double>, Vector256<double>, Vector256<long>, byte)", hash);
    }

    private static void M1555()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.Fixup(In.V256f32(0), In.V256f32(7), In.V256i32(14), 180));
        hash = Hash.Add(hash, Avx512F.VL.Fixup(In.V256f32(11), In.V256f32(18), In.V256i32(25), 81));
        Check.Result(1555, "Avx512F.VL.Fixup(Vector256<float>, Vector256<float>, Vector256<int>, byte)", hash);
    }

    private static void M1556()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.GetMantissa(In.V128f64(0), 10));
        hash = Hash.Add(hash, Avx512F.VL.GetMantissa(In.V128f64(11), 1));
        Check.Result(1556, "Avx512F.VL.GetMantissa(Vector128<double>, byte)", hash);
    }

    private static void M1557()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.GetMantissa(In.V128f32(0), 10));
        hash = Hash.Add(hash, Avx512F.VL.GetMantissa(In.V128f32(11), 1));
        Check.Result(1557, "Avx512F.VL.GetMantissa(Vector128<float>, byte)", hash);
    }

    private static void M1558()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.GetMantissa(In.V256f64(0), 10));
        hash = Hash.Add(hash, Avx512F.VL.GetMantissa(In.V256f64(11), 1));
        Check.Result(1558, "Avx512F.VL.GetMantissa(Vector256<double>, byte)", hash);
    }

    private static void M1559()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.GetMantissa(In.V256f32(0), 10));
        hash = Hash.Add(hash, Avx512F.VL.GetMantissa(In.V256f32(11), 1));
        Check.Result(1559, "Avx512F.VL.GetMantissa(Vector256<float>, byte)", hash);
    }

    private static void M1560()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.TernaryLogic(In.V128f64(0), In.V128f64(7), In.V128f64(14), 180));
        hash = Hash.Add(hash, Avx512F.VL.TernaryLogic(In.V128f64(11), In.V128f64(18), In.V128f64(25), 81));
        Check.Result(1560, "Avx512F.VL.TernaryLogic(Vector128<double>, Vector128<double>, Vector128<double>, byte)", hash);
    }

    private static void M1561()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.TernaryLogic(In.V128f32(0), In.V128f32(7), In.V128f32(14), 180));
        hash = Hash.Add(hash, Avx512F.VL.TernaryLogic(In.V128f32(11), In.V128f32(18), In.V128f32(25), 81));
        Check.Result(1561, "Avx512F.VL.TernaryLogic(Vector128<float>, Vector128<float>, Vector128<float>, byte)", hash);
    }

    private static void M1562()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.TernaryLogic(In.V256f64(0), In.V256f64(7), In.V256f64(14), 180));
        hash = Hash.Add(hash, Avx512F.VL.TernaryLogic(In.V256f64(11), In.V256f64(18), In.V256f64(25), 81));
        Check.Result(1562, "Avx512F.VL.TernaryLogic(Vector256<double>, Vector256<double>, Vector256<double>, byte)", hash);
    }

    private static void M1563()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.TernaryLogic(In.V256f32(0), In.V256f32(7), In.V256f32(14), 180));
        hash = Hash.Add(hash, Avx512F.VL.TernaryLogic(In.V256f32(11), In.V256f32(18), In.V256f32(25), 81));
        Check.Result(1563, "Avx512F.VL.TernaryLogic(Vector256<float>, Vector256<float>, Vector256<float>, byte)", hash);
    }

    private static void M1564()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128Int16(In.V128u32(0)));
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128Int16(In.V128u32(11)));
        Check.Result(1564, "Avx512F.VL.ConvertToVector128Int16(Vector128<uint>)", hash);
    }

    private static void M1565()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128Int16(In.V128u64(0)));
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128Int16(In.V128u64(11)));
        Check.Result(1565, "Avx512F.VL.ConvertToVector128Int16(Vector128<ulong>)", hash);
    }

    private static void M1566()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128Int16(In.V256u32(0)));
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128Int16(In.V256u32(11)));
        Check.Result(1566, "Avx512F.VL.ConvertToVector128Int16(Vector256<uint>)", hash);
    }

    private static void M1567()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128Int16(In.V256u64(0)));
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128Int16(In.V256u64(11)));
        Check.Result(1567, "Avx512F.VL.ConvertToVector128Int16(Vector256<ulong>)", hash);
    }

    private static void M1568()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128Int32(In.V128u64(0)));
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128Int32(In.V128u64(11)));
        Check.Result(1568, "Avx512F.VL.ConvertToVector128Int32(Vector128<ulong>)", hash);
    }

    private static void M1569()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128Int32(In.V256u64(0)));
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128Int32(In.V256u64(11)));
        Check.Result(1569, "Avx512F.VL.ConvertToVector128Int32(Vector256<ulong>)", hash);
    }

    private static void M1570()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128SByte(In.V128u32(0)));
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128SByte(In.V128u32(11)));
        Check.Result(1570, "Avx512F.VL.ConvertToVector128SByte(Vector128<uint>)", hash);
    }

    private static void M1571()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128SByte(In.V128u64(0)));
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128SByte(In.V128u64(11)));
        Check.Result(1571, "Avx512F.VL.ConvertToVector128SByte(Vector128<ulong>)", hash);
    }

    private static void M1572()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128SByte(In.V256u32(0)));
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128SByte(In.V256u32(11)));
        Check.Result(1572, "Avx512F.VL.ConvertToVector128SByte(Vector256<uint>)", hash);
    }

    private static void M1573()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128SByte(In.V256u64(0)));
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128SByte(In.V256u64(11)));
        Check.Result(1573, "Avx512F.VL.ConvertToVector128SByte(Vector256<ulong>)", hash);
    }

    private static void M1574()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128UInt16(In.V128i32(0)));
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128UInt16(In.V128i32(11)));
        Check.Result(1574, "Avx512F.VL.ConvertToVector128UInt16(Vector128<int>)", hash);
    }

    private static void M1575()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128UInt16(In.V128i64(0)));
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128UInt16(In.V128i64(11)));
        Check.Result(1575, "Avx512F.VL.ConvertToVector128UInt16(Vector128<long>)", hash);
    }

    private static void M1576()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128UInt16(In.V256i32(0)));
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128UInt16(In.V256i32(11)));
        Check.Result(1576, "Avx512F.VL.ConvertToVector128UInt16(Vector256<int>)", hash);
    }

    private static void M1577()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128UInt16(In.V256i64(0)));
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128UInt16(In.V256i64(11)));
        Check.Result(1577, "Avx512F.VL.ConvertToVector128UInt16(Vector256<long>)", hash);
    }

    private static void M1578()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128UInt32(In.V128i64(0)));
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128UInt32(In.V128i64(11)));
        Check.Result(1578, "Avx512F.VL.ConvertToVector128UInt32(Vector128<long>)", hash);
    }

    private static void M1579()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128UInt32(In.V256i64(0)));
        hash = Hash.Add(hash, Avx512F.VL.ConvertToVector128UInt32(In.V256i64(11)));
        Check.Result(1579, "Avx512F.VL.ConvertToVector128UInt32(Vector256<long>)", hash);
    }

    private static void M1580()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareEqual(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareEqual(In.V128f64(11), In.V128f64(18)));
        Check.Result(1580, "Avx512F.VL.CompareEqual(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1581()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareEqual(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareEqual(In.V128f32(11), In.V128f32(18)));
        Check.Result(1581, "Avx512F.VL.CompareEqual(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1582()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareEqual(In.V256f64(0), In.V256f64(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareEqual(In.V256f64(11), In.V256f64(18)));
        Check.Result(1582, "Avx512F.VL.CompareEqual(Vector256<double>, Vector256<double>)", hash);
    }

    private static void M1583()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareEqual(In.V256f32(0), In.V256f32(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareEqual(In.V256f32(11), In.V256f32(18)));
        Check.Result(1583, "Avx512F.VL.CompareEqual(Vector256<float>, Vector256<float>)", hash);
    }

    private static void M1584()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareGreaterThan(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareGreaterThan(In.V128f64(11), In.V128f64(18)));
        Check.Result(1584, "Avx512F.VL.CompareGreaterThan(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1585()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareGreaterThan(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareGreaterThan(In.V128f32(11), In.V128f32(18)));
        Check.Result(1585, "Avx512F.VL.CompareGreaterThan(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1586()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareGreaterThan(In.V256f64(0), In.V256f64(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareGreaterThan(In.V256f64(11), In.V256f64(18)));
        Check.Result(1586, "Avx512F.VL.CompareGreaterThan(Vector256<double>, Vector256<double>)", hash);
    }

    private static void M1587()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareGreaterThan(In.V256f32(0), In.V256f32(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareGreaterThan(In.V256f32(11), In.V256f32(18)));
        Check.Result(1587, "Avx512F.VL.CompareGreaterThan(Vector256<float>, Vector256<float>)", hash);
    }

    private static void M1588()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareGreaterThanOrEqual(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareGreaterThanOrEqual(In.V128f64(11), In.V128f64(18)));
        Check.Result(1588, "Avx512F.VL.CompareGreaterThanOrEqual(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1589()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareGreaterThanOrEqual(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareGreaterThanOrEqual(In.V128f32(11), In.V128f32(18)));
        Check.Result(1589, "Avx512F.VL.CompareGreaterThanOrEqual(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1590()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareGreaterThanOrEqual(In.V256f64(0), In.V256f64(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareGreaterThanOrEqual(In.V256f64(11), In.V256f64(18)));
        Check.Result(1590, "Avx512F.VL.CompareGreaterThanOrEqual(Vector256<double>, Vector256<double>)", hash);
    }

    private static void M1591()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareGreaterThanOrEqual(In.V256f32(0), In.V256f32(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareGreaterThanOrEqual(In.V256f32(11), In.V256f32(18)));
        Check.Result(1591, "Avx512F.VL.CompareGreaterThanOrEqual(Vector256<float>, Vector256<float>)", hash);
    }

    private static void M1592()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareLessThan(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareLessThan(In.V128f64(11), In.V128f64(18)));
        Check.Result(1592, "Avx512F.VL.CompareLessThan(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1593()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareLessThan(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareLessThan(In.V128f32(11), In.V128f32(18)));
        Check.Result(1593, "Avx512F.VL.CompareLessThan(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1594()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareLessThan(In.V256f64(0), In.V256f64(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareLessThan(In.V256f64(11), In.V256f64(18)));
        Check.Result(1594, "Avx512F.VL.CompareLessThan(Vector256<double>, Vector256<double>)", hash);
    }

    private static void M1595()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareLessThan(In.V256f32(0), In.V256f32(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareLessThan(In.V256f32(11), In.V256f32(18)));
        Check.Result(1595, "Avx512F.VL.CompareLessThan(Vector256<float>, Vector256<float>)", hash);
    }

    private static void M1596()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareLessThanOrEqual(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareLessThanOrEqual(In.V128f64(11), In.V128f64(18)));
        Check.Result(1596, "Avx512F.VL.CompareLessThanOrEqual(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1597()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareLessThanOrEqual(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareLessThanOrEqual(In.V128f32(11), In.V128f32(18)));
        Check.Result(1597, "Avx512F.VL.CompareLessThanOrEqual(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1598()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareLessThanOrEqual(In.V256f64(0), In.V256f64(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareLessThanOrEqual(In.V256f64(11), In.V256f64(18)));
        Check.Result(1598, "Avx512F.VL.CompareLessThanOrEqual(Vector256<double>, Vector256<double>)", hash);
    }

    private static void M1599()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareLessThanOrEqual(In.V256f32(0), In.V256f32(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareLessThanOrEqual(In.V256f32(11), In.V256f32(18)));
        Check.Result(1599, "Avx512F.VL.CompareLessThanOrEqual(Vector256<float>, Vector256<float>)", hash);
    }

    private static void M1600()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareNotEqual(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareNotEqual(In.V128f64(11), In.V128f64(18)));
        Check.Result(1600, "Avx512F.VL.CompareNotEqual(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1601()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareNotEqual(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareNotEqual(In.V128f32(11), In.V128f32(18)));
        Check.Result(1601, "Avx512F.VL.CompareNotEqual(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1602()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareNotEqual(In.V256f64(0), In.V256f64(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareNotEqual(In.V256f64(11), In.V256f64(18)));
        Check.Result(1602, "Avx512F.VL.CompareNotEqual(Vector256<double>, Vector256<double>)", hash);
    }

    private static void M1603()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareNotEqual(In.V256f32(0), In.V256f32(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareNotEqual(In.V256f32(11), In.V256f32(18)));
        Check.Result(1603, "Avx512F.VL.CompareNotEqual(Vector256<float>, Vector256<float>)", hash);
    }

    private static void M1604()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareNotGreaterThan(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareNotGreaterThan(In.V128f64(11), In.V128f64(18)));
        Check.Result(1604, "Avx512F.VL.CompareNotGreaterThan(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1605()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareNotGreaterThan(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareNotGreaterThan(In.V128f32(11), In.V128f32(18)));
        Check.Result(1605, "Avx512F.VL.CompareNotGreaterThan(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1606()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareNotGreaterThan(In.V256f64(0), In.V256f64(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareNotGreaterThan(In.V256f64(11), In.V256f64(18)));
        Check.Result(1606, "Avx512F.VL.CompareNotGreaterThan(Vector256<double>, Vector256<double>)", hash);
    }

    private static void M1607()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareNotGreaterThan(In.V256f32(0), In.V256f32(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareNotGreaterThan(In.V256f32(11), In.V256f32(18)));
        Check.Result(1607, "Avx512F.VL.CompareNotGreaterThan(Vector256<float>, Vector256<float>)", hash);
    }

    private static void M1608()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareNotGreaterThanOrEqual(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareNotGreaterThanOrEqual(In.V128f64(11), In.V128f64(18)));
        Check.Result(1608, "Avx512F.VL.CompareNotGreaterThanOrEqual(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1609()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareNotGreaterThanOrEqual(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareNotGreaterThanOrEqual(In.V128f32(11), In.V128f32(18)));
        Check.Result(1609, "Avx512F.VL.CompareNotGreaterThanOrEqual(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1610()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareNotGreaterThanOrEqual(In.V256f64(0), In.V256f64(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareNotGreaterThanOrEqual(In.V256f64(11), In.V256f64(18)));
        Check.Result(1610, "Avx512F.VL.CompareNotGreaterThanOrEqual(Vector256<double>, Vector256<double>)", hash);
    }

    private static void M1611()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareNotGreaterThanOrEqual(In.V256f32(0), In.V256f32(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareNotGreaterThanOrEqual(In.V256f32(11), In.V256f32(18)));
        Check.Result(1611, "Avx512F.VL.CompareNotGreaterThanOrEqual(Vector256<float>, Vector256<float>)", hash);
    }

    private static void M1612()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareNotLessThan(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareNotLessThan(In.V128f64(11), In.V128f64(18)));
        Check.Result(1612, "Avx512F.VL.CompareNotLessThan(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1613()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareNotLessThan(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareNotLessThan(In.V128f32(11), In.V128f32(18)));
        Check.Result(1613, "Avx512F.VL.CompareNotLessThan(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1614()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareNotLessThan(In.V256f64(0), In.V256f64(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareNotLessThan(In.V256f64(11), In.V256f64(18)));
        Check.Result(1614, "Avx512F.VL.CompareNotLessThan(Vector256<double>, Vector256<double>)", hash);
    }

    private static void M1615()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareNotLessThan(In.V256f32(0), In.V256f32(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareNotLessThan(In.V256f32(11), In.V256f32(18)));
        Check.Result(1615, "Avx512F.VL.CompareNotLessThan(Vector256<float>, Vector256<float>)", hash);
    }

    private static void M1616()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareNotLessThanOrEqual(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareNotLessThanOrEqual(In.V128f64(11), In.V128f64(18)));
        Check.Result(1616, "Avx512F.VL.CompareNotLessThanOrEqual(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1617()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareNotLessThanOrEqual(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareNotLessThanOrEqual(In.V128f32(11), In.V128f32(18)));
        Check.Result(1617, "Avx512F.VL.CompareNotLessThanOrEqual(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1618()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareNotLessThanOrEqual(In.V256f64(0), In.V256f64(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareNotLessThanOrEqual(In.V256f64(11), In.V256f64(18)));
        Check.Result(1618, "Avx512F.VL.CompareNotLessThanOrEqual(Vector256<double>, Vector256<double>)", hash);
    }

    private static void M1619()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareNotLessThanOrEqual(In.V256f32(0), In.V256f32(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareNotLessThanOrEqual(In.V256f32(11), In.V256f32(18)));
        Check.Result(1619, "Avx512F.VL.CompareNotLessThanOrEqual(Vector256<float>, Vector256<float>)", hash);
    }

    private static void M1620()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareOrdered(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareOrdered(In.V128f64(11), In.V128f64(18)));
        Check.Result(1620, "Avx512F.VL.CompareOrdered(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1621()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareOrdered(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareOrdered(In.V128f32(11), In.V128f32(18)));
        Check.Result(1621, "Avx512F.VL.CompareOrdered(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1622()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareOrdered(In.V256f64(0), In.V256f64(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareOrdered(In.V256f64(11), In.V256f64(18)));
        Check.Result(1622, "Avx512F.VL.CompareOrdered(Vector256<double>, Vector256<double>)", hash);
    }

    private static void M1623()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareOrdered(In.V256f32(0), In.V256f32(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareOrdered(In.V256f32(11), In.V256f32(18)));
        Check.Result(1623, "Avx512F.VL.CompareOrdered(Vector256<float>, Vector256<float>)", hash);
    }

    private static void M1624()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareUnordered(In.V128f64(0), In.V128f64(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareUnordered(In.V128f64(11), In.V128f64(18)));
        Check.Result(1624, "Avx512F.VL.CompareUnordered(Vector128<double>, Vector128<double>)", hash);
    }

    private static void M1625()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareUnordered(In.V128f32(0), In.V128f32(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareUnordered(In.V128f32(11), In.V128f32(18)));
        Check.Result(1625, "Avx512F.VL.CompareUnordered(Vector128<float>, Vector128<float>)", hash);
    }

    private static void M1626()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareUnordered(In.V256f64(0), In.V256f64(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareUnordered(In.V256f64(11), In.V256f64(18)));
        Check.Result(1626, "Avx512F.VL.CompareUnordered(Vector256<double>, Vector256<double>)", hash);
    }

    private static void M1627()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.VL.CompareUnordered(In.V256f32(0), In.V256f32(7)));
        hash = Hash.Add(hash, Avx512F.VL.CompareUnordered(In.V256f32(11), In.V256f32(18)));
        Check.Result(1627, "Avx512F.VL.CompareUnordered(Vector256<float>, Vector256<float>)", hash);
    }

    private static void M1628()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.X64.ConvertToUInt64(In.V128f32(0)));
        hash = Hash.Add(hash, Avx512F.X64.ConvertToUInt64(In.V128f32(11)));
        Check.Result(1628, "Avx512F.X64.ConvertToUInt64(Vector128<float>)", hash);
    }

    private static void M1629()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.X64.ConvertToUInt64(In.V128f64(0)));
        hash = Hash.Add(hash, Avx512F.X64.ConvertToUInt64(In.V128f64(11)));
        Check.Result(1629, "Avx512F.X64.ConvertToUInt64(Vector128<double>)", hash);
    }

    private static void M1630()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.X64.ConvertToUInt64WithTruncation(In.V128f32(0)));
        hash = Hash.Add(hash, Avx512F.X64.ConvertToUInt64WithTruncation(In.V128f32(11)));
        Check.Result(1630, "Avx512F.X64.ConvertToUInt64WithTruncation(Vector128<float>)", hash);
    }

    private static void M1631()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.X64.ConvertToUInt64WithTruncation(In.V128f64(0)));
        hash = Hash.Add(hash, Avx512F.X64.ConvertToUInt64WithTruncation(In.V128f64(11)));
        Check.Result(1631, "Avx512F.X64.ConvertToUInt64WithTruncation(Vector128<double>)", hash);
    }

    private static void M1632()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.X64.ConvertScalarToVector128Single(In.V128f32(0), Data.U64[10]));
        hash = Hash.Add(hash, Avx512F.X64.ConvertScalarToVector128Single(In.V128f32(11), Data.U64[21]));
        Check.Result(1632, "Avx512F.X64.ConvertScalarToVector128Single(Vector128<float>, ulong)", hash);
    }

    private static void M1633()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.X64.ConvertScalarToVector128Double(In.V128f64(0), Data.U64[10]));
        hash = Hash.Add(hash, Avx512F.X64.ConvertScalarToVector128Double(In.V128f64(11), Data.U64[21]));
        Check.Result(1633, "Avx512F.X64.ConvertScalarToVector128Double(Vector128<double>, ulong)", hash);
    }

    private static void M1634()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.X64.ConvertScalarToVector128Double(In.V128f64(0), Data.I64[10], FloatRoundingMode.ToEven));
        hash = Hash.Add(hash, Avx512F.X64.ConvertScalarToVector128Double(In.V128f64(11), Data.I64[21], FloatRoundingMode.ToZero));
        Check.Result(1634, "Avx512F.X64.ConvertScalarToVector128Double(Vector128<double>, long, FloatRoundingMode)", hash);
    }

    private static void M1635()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.X64.ConvertScalarToVector128Double(In.V128f64(0), Data.U64[10], FloatRoundingMode.ToEven));
        hash = Hash.Add(hash, Avx512F.X64.ConvertScalarToVector128Double(In.V128f64(11), Data.U64[21], FloatRoundingMode.ToZero));
        Check.Result(1635, "Avx512F.X64.ConvertScalarToVector128Double(Vector128<double>, ulong, FloatRoundingMode)", hash);
    }

    private static void M1636()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.X64.ConvertScalarToVector128Single(In.V128f32(0), Data.I64[10], FloatRoundingMode.ToEven));
        hash = Hash.Add(hash, Avx512F.X64.ConvertScalarToVector128Single(In.V128f32(11), Data.I64[21], FloatRoundingMode.ToZero));
        Check.Result(1636, "Avx512F.X64.ConvertScalarToVector128Single(Vector128<float>, long, FloatRoundingMode)", hash);
    }

    private static void M1637()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.X64.ConvertScalarToVector128Single(In.V128f32(0), Data.U64[10], FloatRoundingMode.ToEven));
        hash = Hash.Add(hash, Avx512F.X64.ConvertScalarToVector128Single(In.V128f32(11), Data.U64[21], FloatRoundingMode.ToZero));
        Check.Result(1637, "Avx512F.X64.ConvertScalarToVector128Single(Vector128<float>, ulong, FloatRoundingMode)", hash);
    }

    private static void M1638()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.X64.ConvertToInt64(In.V128f64(0), FloatRoundingMode.ToEven));
        hash = Hash.Add(hash, Avx512F.X64.ConvertToInt64(In.V128f64(11), FloatRoundingMode.ToZero));
        Check.Result(1638, "Avx512F.X64.ConvertToInt64(Vector128<double>, FloatRoundingMode)", hash);
    }

    private static void M1639()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.X64.ConvertToInt64(In.V128f32(0), FloatRoundingMode.ToEven));
        hash = Hash.Add(hash, Avx512F.X64.ConvertToInt64(In.V128f32(11), FloatRoundingMode.ToZero));
        Check.Result(1639, "Avx512F.X64.ConvertToInt64(Vector128<float>, FloatRoundingMode)", hash);
    }

    private static void M1640()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.X64.ConvertToUInt64(In.V128f64(0), FloatRoundingMode.ToEven));
        hash = Hash.Add(hash, Avx512F.X64.ConvertToUInt64(In.V128f64(11), FloatRoundingMode.ToZero));
        Check.Result(1640, "Avx512F.X64.ConvertToUInt64(Vector128<double>, FloatRoundingMode)", hash);
    }

    private static void M1641()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Avx512F.X64.ConvertToUInt64(In.V128f32(0), FloatRoundingMode.ToEven));
        hash = Hash.Add(hash, Avx512F.X64.ConvertToUInt64(In.V128f32(11), FloatRoundingMode.ToZero));
        Check.Result(1641, "Avx512F.X64.ConvertToUInt64(Vector128<float>, FloatRoundingMode)", hash);
    }
}
