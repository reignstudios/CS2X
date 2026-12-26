// Written by the generator of the intrinsics classes (see Arm/Sve*.cs of the core library).
using System;
using System.Numerics;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.Arm;

public static class Sve2Tests
{
    public static void Run()
    {
        Check.Begin("Sve2", Sve2.IsSupported);
        if (Sve2.IsSupported)
        {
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
            M1642();
            M1643();
            M1644();
            M1645();
            M1646();
            M1647();
            M1648();
            M1649();
            M1650();
            M1651();
            M1652();
            M1653();
            M1654();
            M1655();
            M1656();
            M1657();
            M1658();
            M1659();
            M1660();
            M1661();
            M1662();
            M1663();
            M1664();
            M1665();
            M1666();
            M1667();
            M1668();
            M1669();
            M1670();
            M1671();
            M1672();
            M1673();
            M1674();
            M1675();
            M1676();
            M1677();
            M1678();
            M1679();
            M1680();
            M1681();
            M1682();
            M1683();
            M1684();
            M1685();
            M1686();
            M1687();
            M1688();
            M1689();
            M1690();
            M1691();
            M1692();
            M1693();
            M1694();
            M1695();
            M1696();
            M1697();
            M1698();
            M1699();
            M1700();
            M1701();
            M1702();
            M1703();
            M1704();
            M1705();
            M1706();
            M1707();
            M1708();
            M1709();
            M1710();
            M1711();
            M1712();
            M1713();
            M1714();
            M1715();
            M1716();
            M1717();
            M1718();
            M1719();
            M1720();
            M1721();
            M1722();
            M1723();
            M1724();
            M1725();
            M1726();
            M1727();
            M1728();
            M1729();
            M1730();
            M1731();
            M1732();
            M1733();
            M1734();
            M1735();
            M1736();
            M1737();
            M1738();
            M1739();
            M1740();
            M1741();
            M1742();
            M1743();
            M1744();
            M1745();
            M1746();
            M1747();
            M1748();
            M1749();
            M1750();
            M1751();
            M1752();
            M1753();
            M1754();
            M1755();
            M1756();
            M1757();
            M1758();
            M1759();
            M1760();
            M1761();
            M1762();
            M1763();
            M1764();
            M1765();
            M1766();
            M1767();
            M1768();
            M1769();
            M1770();
            M1771();
            M1772();
            M1773();
            M1774();
            M1775();
            M1776();
            M1777();
            M1778();
            M1779();
            M1780();
            M1781();
            M1782();
            M1783();
            M1784();
            M1785();
            M1786();
            M1787();
            M1788();
            M1789();
            M1790();
            M1791();
            M1792();
            M1793();
            M1794();
            M1795();
            M1796();
            M1797();
            M1798();
            M1799();
            M1800();
            M1801();
            M1802();
            M1803();
            M1804();
            M1805();
            M1806();
            M1807();
            M1808();
            M1809();
            M1810();
            M1811();
            M1812();
            M1813();
            M1814();
            M1815();
            M1816();
            M1817();
            M1818();
            M1819();
            M1820();
            M1821();
            M1822();
            M1823();
            M1824();
            M1825();
            M1826();
            M1827();
            M1828();
            M1829();
        }
        Check.End(767);
    }

    private static void M1063()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AbsSaturate(In.Vi32(0)));
        hash = Hash.Add(hash, Sve2.AbsSaturate(In.Vi32(11)));
        Check.Result(1063, "Sve2.AbsSaturate(Vector<int>)", hash);
    }

    private static void M1064()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AbsSaturate(In.Vi64(0)));
        hash = Hash.Add(hash, Sve2.AbsSaturate(In.Vi64(11)));
        Check.Result(1064, "Sve2.AbsSaturate(Vector<long>)", hash);
    }

    private static void M1065()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AbsSaturate(In.Vi8(0)));
        hash = Hash.Add(hash, Sve2.AbsSaturate(In.Vi8(11)));
        Check.Result(1065, "Sve2.AbsSaturate(Vector<sbyte>)", hash);
    }

    private static void M1066()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AbsSaturate(In.Vi16(0)));
        hash = Hash.Add(hash, Sve2.AbsSaturate(In.Vi16(11)));
        Check.Result(1066, "Sve2.AbsSaturate(Vector<short>)", hash);
    }

    private static void M1067()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AbsoluteDifferenceAdd(In.Vu8(0), In.Vu8(7), In.Vu8(14)));
        hash = Hash.Add(hash, Sve2.AbsoluteDifferenceAdd(In.Vu8(11), In.Vu8(18), In.Vu8(25)));
        Check.Result(1067, "Sve2.AbsoluteDifferenceAdd(Vector<byte>, Vector<byte>, Vector<byte>)", hash);
    }

    private static void M1068()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AbsoluteDifferenceAdd(In.Vi32(0), In.Vi32(7), In.Vi32(14)));
        hash = Hash.Add(hash, Sve2.AbsoluteDifferenceAdd(In.Vi32(11), In.Vi32(18), In.Vi32(25)));
        Check.Result(1068, "Sve2.AbsoluteDifferenceAdd(Vector<int>, Vector<int>, Vector<int>)", hash);
    }

    private static void M1069()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AbsoluteDifferenceAdd(In.Vi64(0), In.Vi64(7), In.Vi64(14)));
        hash = Hash.Add(hash, Sve2.AbsoluteDifferenceAdd(In.Vi64(11), In.Vi64(18), In.Vi64(25)));
        Check.Result(1069, "Sve2.AbsoluteDifferenceAdd(Vector<long>, Vector<long>, Vector<long>)", hash);
    }

    private static void M1070()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AbsoluteDifferenceAdd(In.Vi8(0), In.Vi8(7), In.Vi8(14)));
        hash = Hash.Add(hash, Sve2.AbsoluteDifferenceAdd(In.Vi8(11), In.Vi8(18), In.Vi8(25)));
        Check.Result(1070, "Sve2.AbsoluteDifferenceAdd(Vector<sbyte>, Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M1071()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AbsoluteDifferenceAdd(In.Vi16(0), In.Vi16(7), In.Vi16(14)));
        hash = Hash.Add(hash, Sve2.AbsoluteDifferenceAdd(In.Vi16(11), In.Vi16(18), In.Vi16(25)));
        Check.Result(1071, "Sve2.AbsoluteDifferenceAdd(Vector<short>, Vector<short>, Vector<short>)", hash);
    }

    private static void M1072()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AbsoluteDifferenceAdd(In.Vu32(0), In.Vu32(7), In.Vu32(14)));
        hash = Hash.Add(hash, Sve2.AbsoluteDifferenceAdd(In.Vu32(11), In.Vu32(18), In.Vu32(25)));
        Check.Result(1072, "Sve2.AbsoluteDifferenceAdd(Vector<uint>, Vector<uint>, Vector<uint>)", hash);
    }

    private static void M1073()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AbsoluteDifferenceAdd(In.Vu64(0), In.Vu64(7), In.Vu64(14)));
        hash = Hash.Add(hash, Sve2.AbsoluteDifferenceAdd(In.Vu64(11), In.Vu64(18), In.Vu64(25)));
        Check.Result(1073, "Sve2.AbsoluteDifferenceAdd(Vector<ulong>, Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M1074()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AbsoluteDifferenceAdd(In.Vu16(0), In.Vu16(7), In.Vu16(14)));
        hash = Hash.Add(hash, Sve2.AbsoluteDifferenceAdd(In.Vu16(11), In.Vu16(18), In.Vu16(25)));
        Check.Result(1074, "Sve2.AbsoluteDifferenceAdd(Vector<ushort>, Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M1075()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AbsoluteDifferenceWideningEven(In.Vu8(0), In.Vu8(7)));
        hash = Hash.Add(hash, Sve2.AbsoluteDifferenceWideningEven(In.Vu8(11), In.Vu8(18)));
        Check.Result(1075, "Sve2.AbsoluteDifferenceWideningEven(Vector<byte>, Vector<byte>)", hash);
    }

    private static void M1076()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AbsoluteDifferenceWideningEven(In.Vi32(0), In.Vi32(7)));
        hash = Hash.Add(hash, Sve2.AbsoluteDifferenceWideningEven(In.Vi32(11), In.Vi32(18)));
        Check.Result(1076, "Sve2.AbsoluteDifferenceWideningEven(Vector<int>, Vector<int>)", hash);
    }

    private static void M1077()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AbsoluteDifferenceWideningEven(In.Vi8(0), In.Vi8(7)));
        hash = Hash.Add(hash, Sve2.AbsoluteDifferenceWideningEven(In.Vi8(11), In.Vi8(18)));
        Check.Result(1077, "Sve2.AbsoluteDifferenceWideningEven(Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M1078()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AbsoluteDifferenceWideningEven(In.Vi16(0), In.Vi16(7)));
        hash = Hash.Add(hash, Sve2.AbsoluteDifferenceWideningEven(In.Vi16(11), In.Vi16(18)));
        Check.Result(1078, "Sve2.AbsoluteDifferenceWideningEven(Vector<short>, Vector<short>)", hash);
    }

    private static void M1079()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AbsoluteDifferenceWideningEven(In.Vu32(0), In.Vu32(7)));
        hash = Hash.Add(hash, Sve2.AbsoluteDifferenceWideningEven(In.Vu32(11), In.Vu32(18)));
        Check.Result(1079, "Sve2.AbsoluteDifferenceWideningEven(Vector<uint>, Vector<uint>)", hash);
    }

    private static void M1080()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AbsoluteDifferenceWideningEven(In.Vu16(0), In.Vu16(7)));
        hash = Hash.Add(hash, Sve2.AbsoluteDifferenceWideningEven(In.Vu16(11), In.Vu16(18)));
        Check.Result(1080, "Sve2.AbsoluteDifferenceWideningEven(Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M1081()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AbsoluteDifferenceWideningLowerAndAddEven(In.Vi32(0), In.Vi16(7), In.Vi16(14)));
        hash = Hash.Add(hash, Sve2.AbsoluteDifferenceWideningLowerAndAddEven(In.Vi32(11), In.Vi16(18), In.Vi16(25)));
        Check.Result(1081, "Sve2.AbsoluteDifferenceWideningLowerAndAddEven(Vector<int>, Vector<short>, Vector<short>)", hash);
    }

    private static void M1082()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AbsoluteDifferenceWideningLowerAndAddEven(In.Vi64(0), In.Vi32(7), In.Vi32(14)));
        hash = Hash.Add(hash, Sve2.AbsoluteDifferenceWideningLowerAndAddEven(In.Vi64(11), In.Vi32(18), In.Vi32(25)));
        Check.Result(1082, "Sve2.AbsoluteDifferenceWideningLowerAndAddEven(Vector<long>, Vector<int>, Vector<int>)", hash);
    }

    private static void M1083()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AbsoluteDifferenceWideningLowerAndAddEven(In.Vi16(0), In.Vi8(7), In.Vi8(14)));
        hash = Hash.Add(hash, Sve2.AbsoluteDifferenceWideningLowerAndAddEven(In.Vi16(11), In.Vi8(18), In.Vi8(25)));
        Check.Result(1083, "Sve2.AbsoluteDifferenceWideningLowerAndAddEven(Vector<short>, Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M1084()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AbsoluteDifferenceWideningLowerAndAddEven(In.Vu32(0), In.Vu16(7), In.Vu16(14)));
        hash = Hash.Add(hash, Sve2.AbsoluteDifferenceWideningLowerAndAddEven(In.Vu32(11), In.Vu16(18), In.Vu16(25)));
        Check.Result(1084, "Sve2.AbsoluteDifferenceWideningLowerAndAddEven(Vector<uint>, Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M1085()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AbsoluteDifferenceWideningLowerAndAddEven(In.Vu64(0), In.Vu32(7), In.Vu32(14)));
        hash = Hash.Add(hash, Sve2.AbsoluteDifferenceWideningLowerAndAddEven(In.Vu64(11), In.Vu32(18), In.Vu32(25)));
        Check.Result(1085, "Sve2.AbsoluteDifferenceWideningLowerAndAddEven(Vector<ulong>, Vector<uint>, Vector<uint>)", hash);
    }

    private static void M1086()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AbsoluteDifferenceWideningLowerAndAddEven(In.Vu16(0), In.Vu8(7), In.Vu8(14)));
        hash = Hash.Add(hash, Sve2.AbsoluteDifferenceWideningLowerAndAddEven(In.Vu16(11), In.Vu8(18), In.Vu8(25)));
        Check.Result(1086, "Sve2.AbsoluteDifferenceWideningLowerAndAddEven(Vector<ushort>, Vector<byte>, Vector<byte>)", hash);
    }

    private static void M1087()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AbsoluteDifferenceWideningLowerAndAddOdd(In.Vi32(0), In.Vi16(7), In.Vi16(14)));
        hash = Hash.Add(hash, Sve2.AbsoluteDifferenceWideningLowerAndAddOdd(In.Vi32(11), In.Vi16(18), In.Vi16(25)));
        Check.Result(1087, "Sve2.AbsoluteDifferenceWideningLowerAndAddOdd(Vector<int>, Vector<short>, Vector<short>)", hash);
    }

    private static void M1088()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AbsoluteDifferenceWideningLowerAndAddOdd(In.Vi64(0), In.Vi32(7), In.Vi32(14)));
        hash = Hash.Add(hash, Sve2.AbsoluteDifferenceWideningLowerAndAddOdd(In.Vi64(11), In.Vi32(18), In.Vi32(25)));
        Check.Result(1088, "Sve2.AbsoluteDifferenceWideningLowerAndAddOdd(Vector<long>, Vector<int>, Vector<int>)", hash);
    }

    private static void M1089()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AbsoluteDifferenceWideningLowerAndAddOdd(In.Vi16(0), In.Vi8(7), In.Vi8(14)));
        hash = Hash.Add(hash, Sve2.AbsoluteDifferenceWideningLowerAndAddOdd(In.Vi16(11), In.Vi8(18), In.Vi8(25)));
        Check.Result(1089, "Sve2.AbsoluteDifferenceWideningLowerAndAddOdd(Vector<short>, Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M1090()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AbsoluteDifferenceWideningLowerAndAddOdd(In.Vu32(0), In.Vu16(7), In.Vu16(14)));
        hash = Hash.Add(hash, Sve2.AbsoluteDifferenceWideningLowerAndAddOdd(In.Vu32(11), In.Vu16(18), In.Vu16(25)));
        Check.Result(1090, "Sve2.AbsoluteDifferenceWideningLowerAndAddOdd(Vector<uint>, Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M1091()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AbsoluteDifferenceWideningLowerAndAddOdd(In.Vu64(0), In.Vu32(7), In.Vu32(14)));
        hash = Hash.Add(hash, Sve2.AbsoluteDifferenceWideningLowerAndAddOdd(In.Vu64(11), In.Vu32(18), In.Vu32(25)));
        Check.Result(1091, "Sve2.AbsoluteDifferenceWideningLowerAndAddOdd(Vector<ulong>, Vector<uint>, Vector<uint>)", hash);
    }

    private static void M1092()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AbsoluteDifferenceWideningLowerAndAddOdd(In.Vu16(0), In.Vu8(7), In.Vu8(14)));
        hash = Hash.Add(hash, Sve2.AbsoluteDifferenceWideningLowerAndAddOdd(In.Vu16(11), In.Vu8(18), In.Vu8(25)));
        Check.Result(1092, "Sve2.AbsoluteDifferenceWideningLowerAndAddOdd(Vector<ushort>, Vector<byte>, Vector<byte>)", hash);
    }

    private static void M1093()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AbsoluteDifferenceWideningOdd(In.Vu8(0), In.Vu8(7)));
        hash = Hash.Add(hash, Sve2.AbsoluteDifferenceWideningOdd(In.Vu8(11), In.Vu8(18)));
        Check.Result(1093, "Sve2.AbsoluteDifferenceWideningOdd(Vector<byte>, Vector<byte>)", hash);
    }

    private static void M1094()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AbsoluteDifferenceWideningOdd(In.Vi32(0), In.Vi32(7)));
        hash = Hash.Add(hash, Sve2.AbsoluteDifferenceWideningOdd(In.Vi32(11), In.Vi32(18)));
        Check.Result(1094, "Sve2.AbsoluteDifferenceWideningOdd(Vector<int>, Vector<int>)", hash);
    }

    private static void M1095()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AbsoluteDifferenceWideningOdd(In.Vi8(0), In.Vi8(7)));
        hash = Hash.Add(hash, Sve2.AbsoluteDifferenceWideningOdd(In.Vi8(11), In.Vi8(18)));
        Check.Result(1095, "Sve2.AbsoluteDifferenceWideningOdd(Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M1096()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AbsoluteDifferenceWideningOdd(In.Vi16(0), In.Vi16(7)));
        hash = Hash.Add(hash, Sve2.AbsoluteDifferenceWideningOdd(In.Vi16(11), In.Vi16(18)));
        Check.Result(1096, "Sve2.AbsoluteDifferenceWideningOdd(Vector<short>, Vector<short>)", hash);
    }

    private static void M1097()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AbsoluteDifferenceWideningOdd(In.Vu32(0), In.Vu32(7)));
        hash = Hash.Add(hash, Sve2.AbsoluteDifferenceWideningOdd(In.Vu32(11), In.Vu32(18)));
        Check.Result(1097, "Sve2.AbsoluteDifferenceWideningOdd(Vector<uint>, Vector<uint>)", hash);
    }

    private static void M1098()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AbsoluteDifferenceWideningOdd(In.Vu16(0), In.Vu16(7)));
        hash = Hash.Add(hash, Sve2.AbsoluteDifferenceWideningOdd(In.Vu16(11), In.Vu16(18)));
        Check.Result(1098, "Sve2.AbsoluteDifferenceWideningOdd(Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M1099()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddCarryWideningEven(In.Vu32(0), In.Vu32(7), In.Vu32(14)));
        hash = Hash.Add(hash, Sve2.AddCarryWideningEven(In.Vu32(11), In.Vu32(18), In.Vu32(25)));
        Check.Result(1099, "Sve2.AddCarryWideningEven(Vector<uint>, Vector<uint>, Vector<uint>)", hash);
    }

    private static void M1100()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddCarryWideningEven(In.Vu64(0), In.Vu64(7), In.Vu64(14)));
        hash = Hash.Add(hash, Sve2.AddCarryWideningEven(In.Vu64(11), In.Vu64(18), In.Vu64(25)));
        Check.Result(1100, "Sve2.AddCarryWideningEven(Vector<ulong>, Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M1101()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddCarryWideningOdd(In.Vu32(0), In.Vu32(7), In.Vu32(14)));
        hash = Hash.Add(hash, Sve2.AddCarryWideningOdd(In.Vu32(11), In.Vu32(18), In.Vu32(25)));
        Check.Result(1101, "Sve2.AddCarryWideningOdd(Vector<uint>, Vector<uint>, Vector<uint>)", hash);
    }

    private static void M1102()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddCarryWideningOdd(In.Vu64(0), In.Vu64(7), In.Vu64(14)));
        hash = Hash.Add(hash, Sve2.AddCarryWideningOdd(In.Vu64(11), In.Vu64(18), In.Vu64(25)));
        Check.Result(1102, "Sve2.AddCarryWideningOdd(Vector<ulong>, Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M1103()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddHighNarrowingEven(In.Vi32(0), In.Vi32(7)));
        hash = Hash.Add(hash, Sve2.AddHighNarrowingEven(In.Vi32(11), In.Vi32(18)));
        Check.Result(1103, "Sve2.AddHighNarrowingEven(Vector<int>, Vector<int>)", hash);
    }

    private static void M1104()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddHighNarrowingEven(In.Vi64(0), In.Vi64(7)));
        hash = Hash.Add(hash, Sve2.AddHighNarrowingEven(In.Vi64(11), In.Vi64(18)));
        Check.Result(1104, "Sve2.AddHighNarrowingEven(Vector<long>, Vector<long>)", hash);
    }

    private static void M1105()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddHighNarrowingEven(In.Vi16(0), In.Vi16(7)));
        hash = Hash.Add(hash, Sve2.AddHighNarrowingEven(In.Vi16(11), In.Vi16(18)));
        Check.Result(1105, "Sve2.AddHighNarrowingEven(Vector<short>, Vector<short>)", hash);
    }

    private static void M1106()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddHighNarrowingEven(In.Vu32(0), In.Vu32(7)));
        hash = Hash.Add(hash, Sve2.AddHighNarrowingEven(In.Vu32(11), In.Vu32(18)));
        Check.Result(1106, "Sve2.AddHighNarrowingEven(Vector<uint>, Vector<uint>)", hash);
    }

    private static void M1107()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddHighNarrowingEven(In.Vu64(0), In.Vu64(7)));
        hash = Hash.Add(hash, Sve2.AddHighNarrowingEven(In.Vu64(11), In.Vu64(18)));
        Check.Result(1107, "Sve2.AddHighNarrowingEven(Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M1108()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddHighNarrowingEven(In.Vu16(0), In.Vu16(7)));
        hash = Hash.Add(hash, Sve2.AddHighNarrowingEven(In.Vu16(11), In.Vu16(18)));
        Check.Result(1108, "Sve2.AddHighNarrowingEven(Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M1109()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddHighNarrowingOdd(In.Vu8(0), In.Vu16(7), In.Vu16(14)));
        hash = Hash.Add(hash, Sve2.AddHighNarrowingOdd(In.Vu8(11), In.Vu16(18), In.Vu16(25)));
        Check.Result(1109, "Sve2.AddHighNarrowingOdd(Vector<byte>, Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M1110()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddHighNarrowingOdd(In.Vi32(0), In.Vi64(7), In.Vi64(14)));
        hash = Hash.Add(hash, Sve2.AddHighNarrowingOdd(In.Vi32(11), In.Vi64(18), In.Vi64(25)));
        Check.Result(1110, "Sve2.AddHighNarrowingOdd(Vector<int>, Vector<long>, Vector<long>)", hash);
    }

    private static void M1111()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddHighNarrowingOdd(In.Vi8(0), In.Vi16(7), In.Vi16(14)));
        hash = Hash.Add(hash, Sve2.AddHighNarrowingOdd(In.Vi8(11), In.Vi16(18), In.Vi16(25)));
        Check.Result(1111, "Sve2.AddHighNarrowingOdd(Vector<sbyte>, Vector<short>, Vector<short>)", hash);
    }

    private static void M1112()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddHighNarrowingOdd(In.Vi16(0), In.Vi32(7), In.Vi32(14)));
        hash = Hash.Add(hash, Sve2.AddHighNarrowingOdd(In.Vi16(11), In.Vi32(18), In.Vi32(25)));
        Check.Result(1112, "Sve2.AddHighNarrowingOdd(Vector<short>, Vector<int>, Vector<int>)", hash);
    }

    private static void M1113()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddHighNarrowingOdd(In.Vu32(0), In.Vu64(7), In.Vu64(14)));
        hash = Hash.Add(hash, Sve2.AddHighNarrowingOdd(In.Vu32(11), In.Vu64(18), In.Vu64(25)));
        Check.Result(1113, "Sve2.AddHighNarrowingOdd(Vector<uint>, Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M1114()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddHighNarrowingOdd(In.Vu16(0), In.Vu32(7), In.Vu32(14)));
        hash = Hash.Add(hash, Sve2.AddHighNarrowingOdd(In.Vu16(11), In.Vu32(18), In.Vu32(25)));
        Check.Result(1114, "Sve2.AddHighNarrowingOdd(Vector<ushort>, Vector<uint>, Vector<uint>)", hash);
    }

    private static void M1115()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddPairwise(In.Vu8(0), In.Vu8(7)));
        hash = Hash.Add(hash, Sve2.AddPairwise(In.Vu8(11), In.Vu8(18)));
        Check.Result(1115, "Sve2.AddPairwise(Vector<byte>, Vector<byte>)", hash);
    }

    private static void M1116()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddPairwise(In.Vf64(0), In.Vf64(7)));
        hash = Hash.Add(hash, Sve2.AddPairwise(In.Vf64(11), In.Vf64(18)));
        Check.Result(1116, "Sve2.AddPairwise(Vector<double>, Vector<double>)", hash);
    }

    private static void M1117()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddPairwise(In.Vf32(0), In.Vf32(7)));
        hash = Hash.Add(hash, Sve2.AddPairwise(In.Vf32(11), In.Vf32(18)));
        Check.Result(1117, "Sve2.AddPairwise(Vector<float>, Vector<float>)", hash);
    }

    private static void M1118()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddPairwise(In.Vi32(0), In.Vi32(7)));
        hash = Hash.Add(hash, Sve2.AddPairwise(In.Vi32(11), In.Vi32(18)));
        Check.Result(1118, "Sve2.AddPairwise(Vector<int>, Vector<int>)", hash);
    }

    private static void M1119()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddPairwise(In.Vi64(0), In.Vi64(7)));
        hash = Hash.Add(hash, Sve2.AddPairwise(In.Vi64(11), In.Vi64(18)));
        Check.Result(1119, "Sve2.AddPairwise(Vector<long>, Vector<long>)", hash);
    }

    private static void M1120()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddPairwise(In.Vi8(0), In.Vi8(7)));
        hash = Hash.Add(hash, Sve2.AddPairwise(In.Vi8(11), In.Vi8(18)));
        Check.Result(1120, "Sve2.AddPairwise(Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M1121()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddPairwise(In.Vi16(0), In.Vi16(7)));
        hash = Hash.Add(hash, Sve2.AddPairwise(In.Vi16(11), In.Vi16(18)));
        Check.Result(1121, "Sve2.AddPairwise(Vector<short>, Vector<short>)", hash);
    }

    private static void M1122()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddPairwise(In.Vu32(0), In.Vu32(7)));
        hash = Hash.Add(hash, Sve2.AddPairwise(In.Vu32(11), In.Vu32(18)));
        Check.Result(1122, "Sve2.AddPairwise(Vector<uint>, Vector<uint>)", hash);
    }

    private static void M1123()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddPairwise(In.Vu64(0), In.Vu64(7)));
        hash = Hash.Add(hash, Sve2.AddPairwise(In.Vu64(11), In.Vu64(18)));
        Check.Result(1123, "Sve2.AddPairwise(Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M1124()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddPairwise(In.Vu16(0), In.Vu16(7)));
        hash = Hash.Add(hash, Sve2.AddPairwise(In.Vu16(11), In.Vu16(18)));
        Check.Result(1124, "Sve2.AddPairwise(Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M1125()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddPairwiseWideningAndAdd(In.Vi32(0), In.Vi16(7)));
        hash = Hash.Add(hash, Sve2.AddPairwiseWideningAndAdd(In.Vi32(11), In.Vi16(18)));
        Check.Result(1125, "Sve2.AddPairwiseWideningAndAdd(Vector<int>, Vector<short>)", hash);
    }

    private static void M1126()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddPairwiseWideningAndAdd(In.Vi64(0), In.Vi32(7)));
        hash = Hash.Add(hash, Sve2.AddPairwiseWideningAndAdd(In.Vi64(11), In.Vi32(18)));
        Check.Result(1126, "Sve2.AddPairwiseWideningAndAdd(Vector<long>, Vector<int>)", hash);
    }

    private static void M1127()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddPairwiseWideningAndAdd(In.Vi16(0), In.Vi8(7)));
        hash = Hash.Add(hash, Sve2.AddPairwiseWideningAndAdd(In.Vi16(11), In.Vi8(18)));
        Check.Result(1127, "Sve2.AddPairwiseWideningAndAdd(Vector<short>, Vector<sbyte>)", hash);
    }

    private static void M1128()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddPairwiseWideningAndAdd(In.Vu32(0), In.Vu16(7)));
        hash = Hash.Add(hash, Sve2.AddPairwiseWideningAndAdd(In.Vu32(11), In.Vu16(18)));
        Check.Result(1128, "Sve2.AddPairwiseWideningAndAdd(Vector<uint>, Vector<ushort>)", hash);
    }

    private static void M1129()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddPairwiseWideningAndAdd(In.Vu64(0), In.Vu32(7)));
        hash = Hash.Add(hash, Sve2.AddPairwiseWideningAndAdd(In.Vu64(11), In.Vu32(18)));
        Check.Result(1129, "Sve2.AddPairwiseWideningAndAdd(Vector<ulong>, Vector<uint>)", hash);
    }

    private static void M1130()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddPairwiseWideningAndAdd(In.Vu16(0), In.Vu8(7)));
        hash = Hash.Add(hash, Sve2.AddPairwiseWideningAndAdd(In.Vu16(11), In.Vu8(18)));
        Check.Result(1130, "Sve2.AddPairwiseWideningAndAdd(Vector<ushort>, Vector<byte>)", hash);
    }

    private static void M1131()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddRotateComplex(In.Vu8(0), In.Vu8(7), 1));
        hash = Hash.Add(hash, Sve2.AddRotateComplex(In.Vu8(11), In.Vu8(18), 1));
        Check.Result(1131, "Sve2.AddRotateComplex(Vector<byte>, Vector<byte>, byte)", hash);
    }

    private static void M1132()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddRotateComplex(In.Vi32(0), In.Vi32(7), 1));
        hash = Hash.Add(hash, Sve2.AddRotateComplex(In.Vi32(11), In.Vi32(18), 1));
        Check.Result(1132, "Sve2.AddRotateComplex(Vector<int>, Vector<int>, byte)", hash);
    }

    private static void M1133()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddRotateComplex(In.Vi64(0), In.Vi64(7), 1));
        hash = Hash.Add(hash, Sve2.AddRotateComplex(In.Vi64(11), In.Vi64(18), 1));
        Check.Result(1133, "Sve2.AddRotateComplex(Vector<long>, Vector<long>, byte)", hash);
    }

    private static void M1134()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddRotateComplex(In.Vi8(0), In.Vi8(7), 1));
        hash = Hash.Add(hash, Sve2.AddRotateComplex(In.Vi8(11), In.Vi8(18), 1));
        Check.Result(1134, "Sve2.AddRotateComplex(Vector<sbyte>, Vector<sbyte>, byte)", hash);
    }

    private static void M1135()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddRotateComplex(In.Vi16(0), In.Vi16(7), 1));
        hash = Hash.Add(hash, Sve2.AddRotateComplex(In.Vi16(11), In.Vi16(18), 1));
        Check.Result(1135, "Sve2.AddRotateComplex(Vector<short>, Vector<short>, byte)", hash);
    }

    private static void M1136()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddRotateComplex(In.Vu32(0), In.Vu32(7), 1));
        hash = Hash.Add(hash, Sve2.AddRotateComplex(In.Vu32(11), In.Vu32(18), 1));
        Check.Result(1136, "Sve2.AddRotateComplex(Vector<uint>, Vector<uint>, byte)", hash);
    }

    private static void M1137()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddRotateComplex(In.Vu64(0), In.Vu64(7), 1));
        hash = Hash.Add(hash, Sve2.AddRotateComplex(In.Vu64(11), In.Vu64(18), 1));
        Check.Result(1137, "Sve2.AddRotateComplex(Vector<ulong>, Vector<ulong>, byte)", hash);
    }

    private static void M1138()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddRotateComplex(In.Vu16(0), In.Vu16(7), 1));
        hash = Hash.Add(hash, Sve2.AddRotateComplex(In.Vu16(11), In.Vu16(18), 1));
        Check.Result(1138, "Sve2.AddRotateComplex(Vector<ushort>, Vector<ushort>, byte)", hash);
    }

    private static void M1139()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddRoundedHighNarrowingEven(In.Vi32(0), In.Vi32(7)));
        hash = Hash.Add(hash, Sve2.AddRoundedHighNarrowingEven(In.Vi32(11), In.Vi32(18)));
        Check.Result(1139, "Sve2.AddRoundedHighNarrowingEven(Vector<int>, Vector<int>)", hash);
    }

    private static void M1140()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddRoundedHighNarrowingEven(In.Vi64(0), In.Vi64(7)));
        hash = Hash.Add(hash, Sve2.AddRoundedHighNarrowingEven(In.Vi64(11), In.Vi64(18)));
        Check.Result(1140, "Sve2.AddRoundedHighNarrowingEven(Vector<long>, Vector<long>)", hash);
    }

    private static void M1141()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddRoundedHighNarrowingEven(In.Vi16(0), In.Vi16(7)));
        hash = Hash.Add(hash, Sve2.AddRoundedHighNarrowingEven(In.Vi16(11), In.Vi16(18)));
        Check.Result(1141, "Sve2.AddRoundedHighNarrowingEven(Vector<short>, Vector<short>)", hash);
    }

    private static void M1142()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddRoundedHighNarrowingEven(In.Vu32(0), In.Vu32(7)));
        hash = Hash.Add(hash, Sve2.AddRoundedHighNarrowingEven(In.Vu32(11), In.Vu32(18)));
        Check.Result(1142, "Sve2.AddRoundedHighNarrowingEven(Vector<uint>, Vector<uint>)", hash);
    }

    private static void M1143()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddRoundedHighNarrowingEven(In.Vu64(0), In.Vu64(7)));
        hash = Hash.Add(hash, Sve2.AddRoundedHighNarrowingEven(In.Vu64(11), In.Vu64(18)));
        Check.Result(1143, "Sve2.AddRoundedHighNarrowingEven(Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M1144()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddRoundedHighNarrowingEven(In.Vu16(0), In.Vu16(7)));
        hash = Hash.Add(hash, Sve2.AddRoundedHighNarrowingEven(In.Vu16(11), In.Vu16(18)));
        Check.Result(1144, "Sve2.AddRoundedHighNarrowingEven(Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M1145()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddRoundedHighNarrowingOdd(In.Vu8(0), In.Vu16(7), In.Vu16(14)));
        hash = Hash.Add(hash, Sve2.AddRoundedHighNarrowingOdd(In.Vu8(11), In.Vu16(18), In.Vu16(25)));
        Check.Result(1145, "Sve2.AddRoundedHighNarrowingOdd(Vector<byte>, Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M1146()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddRoundedHighNarrowingOdd(In.Vi32(0), In.Vi64(7), In.Vi64(14)));
        hash = Hash.Add(hash, Sve2.AddRoundedHighNarrowingOdd(In.Vi32(11), In.Vi64(18), In.Vi64(25)));
        Check.Result(1146, "Sve2.AddRoundedHighNarrowingOdd(Vector<int>, Vector<long>, Vector<long>)", hash);
    }

    private static void M1147()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddRoundedHighNarrowingOdd(In.Vi8(0), In.Vi16(7), In.Vi16(14)));
        hash = Hash.Add(hash, Sve2.AddRoundedHighNarrowingOdd(In.Vi8(11), In.Vi16(18), In.Vi16(25)));
        Check.Result(1147, "Sve2.AddRoundedHighNarrowingOdd(Vector<sbyte>, Vector<short>, Vector<short>)", hash);
    }

    private static void M1148()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddRoundedHighNarrowingOdd(In.Vi16(0), In.Vi32(7), In.Vi32(14)));
        hash = Hash.Add(hash, Sve2.AddRoundedHighNarrowingOdd(In.Vi16(11), In.Vi32(18), In.Vi32(25)));
        Check.Result(1148, "Sve2.AddRoundedHighNarrowingOdd(Vector<short>, Vector<int>, Vector<int>)", hash);
    }

    private static void M1149()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddRoundedHighNarrowingOdd(In.Vu32(0), In.Vu64(7), In.Vu64(14)));
        hash = Hash.Add(hash, Sve2.AddRoundedHighNarrowingOdd(In.Vu32(11), In.Vu64(18), In.Vu64(25)));
        Check.Result(1149, "Sve2.AddRoundedHighNarrowingOdd(Vector<uint>, Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M1150()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddRoundedHighNarrowingOdd(In.Vu16(0), In.Vu32(7), In.Vu32(14)));
        hash = Hash.Add(hash, Sve2.AddRoundedHighNarrowingOdd(In.Vu16(11), In.Vu32(18), In.Vu32(25)));
        Check.Result(1150, "Sve2.AddRoundedHighNarrowingOdd(Vector<ushort>, Vector<uint>, Vector<uint>)", hash);
    }

    private static void M1151()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddSaturate(In.Vu8(0), In.Vu8(7)));
        hash = Hash.Add(hash, Sve2.AddSaturate(In.Vu8(11), In.Vu8(18)));
        Check.Result(1151, "Sve2.AddSaturate(Vector<byte>, Vector<byte>)", hash);
    }

    private static void M1152()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddSaturate(In.Vu8(0), In.Vi8(7)));
        hash = Hash.Add(hash, Sve2.AddSaturate(In.Vu8(11), In.Vi8(18)));
        Check.Result(1152, "Sve2.AddSaturate(Vector<byte>, Vector<sbyte>)", hash);
    }

    private static void M1153()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddSaturate(In.Vi32(0), In.Vi32(7)));
        hash = Hash.Add(hash, Sve2.AddSaturate(In.Vi32(11), In.Vi32(18)));
        Check.Result(1153, "Sve2.AddSaturate(Vector<int>, Vector<int>)", hash);
    }

    private static void M1154()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddSaturate(In.Vi32(0), In.Vu32(7)));
        hash = Hash.Add(hash, Sve2.AddSaturate(In.Vi32(11), In.Vu32(18)));
        Check.Result(1154, "Sve2.AddSaturate(Vector<int>, Vector<uint>)", hash);
    }

    private static void M1155()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddSaturate(In.Vi64(0), In.Vi64(7)));
        hash = Hash.Add(hash, Sve2.AddSaturate(In.Vi64(11), In.Vi64(18)));
        Check.Result(1155, "Sve2.AddSaturate(Vector<long>, Vector<long>)", hash);
    }

    private static void M1156()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddSaturate(In.Vi64(0), In.Vu64(7)));
        hash = Hash.Add(hash, Sve2.AddSaturate(In.Vi64(11), In.Vu64(18)));
        Check.Result(1156, "Sve2.AddSaturate(Vector<long>, Vector<ulong>)", hash);
    }

    private static void M1157()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddSaturate(In.Vi8(0), In.Vu8(7)));
        hash = Hash.Add(hash, Sve2.AddSaturate(In.Vi8(11), In.Vu8(18)));
        Check.Result(1157, "Sve2.AddSaturate(Vector<sbyte>, Vector<byte>)", hash);
    }

    private static void M1158()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddSaturate(In.Vi8(0), In.Vi8(7)));
        hash = Hash.Add(hash, Sve2.AddSaturate(In.Vi8(11), In.Vi8(18)));
        Check.Result(1158, "Sve2.AddSaturate(Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M1159()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddSaturate(In.Vi16(0), In.Vi16(7)));
        hash = Hash.Add(hash, Sve2.AddSaturate(In.Vi16(11), In.Vi16(18)));
        Check.Result(1159, "Sve2.AddSaturate(Vector<short>, Vector<short>)", hash);
    }

    private static void M1160()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddSaturate(In.Vi16(0), In.Vu16(7)));
        hash = Hash.Add(hash, Sve2.AddSaturate(In.Vi16(11), In.Vu16(18)));
        Check.Result(1160, "Sve2.AddSaturate(Vector<short>, Vector<ushort>)", hash);
    }

    private static void M1161()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddSaturate(In.Vu32(0), In.Vi32(7)));
        hash = Hash.Add(hash, Sve2.AddSaturate(In.Vu32(11), In.Vi32(18)));
        Check.Result(1161, "Sve2.AddSaturate(Vector<uint>, Vector<int>)", hash);
    }

    private static void M1162()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddSaturate(In.Vu32(0), In.Vu32(7)));
        hash = Hash.Add(hash, Sve2.AddSaturate(In.Vu32(11), In.Vu32(18)));
        Check.Result(1162, "Sve2.AddSaturate(Vector<uint>, Vector<uint>)", hash);
    }

    private static void M1163()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddSaturate(In.Vu64(0), In.Vi64(7)));
        hash = Hash.Add(hash, Sve2.AddSaturate(In.Vu64(11), In.Vi64(18)));
        Check.Result(1163, "Sve2.AddSaturate(Vector<ulong>, Vector<long>)", hash);
    }

    private static void M1164()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddSaturate(In.Vu64(0), In.Vu64(7)));
        hash = Hash.Add(hash, Sve2.AddSaturate(In.Vu64(11), In.Vu64(18)));
        Check.Result(1164, "Sve2.AddSaturate(Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M1165()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddSaturate(In.Vu16(0), In.Vi16(7)));
        hash = Hash.Add(hash, Sve2.AddSaturate(In.Vu16(11), In.Vi16(18)));
        Check.Result(1165, "Sve2.AddSaturate(Vector<ushort>, Vector<short>)", hash);
    }

    private static void M1166()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddSaturate(In.Vu16(0), In.Vu16(7)));
        hash = Hash.Add(hash, Sve2.AddSaturate(In.Vu16(11), In.Vu16(18)));
        Check.Result(1166, "Sve2.AddSaturate(Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M1167()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddSaturateRotateComplex(In.Vi32(0), In.Vi32(7), 1));
        hash = Hash.Add(hash, Sve2.AddSaturateRotateComplex(In.Vi32(11), In.Vi32(18), 1));
        Check.Result(1167, "Sve2.AddSaturateRotateComplex(Vector<int>, Vector<int>, byte)", hash);
    }

    private static void M1168()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddSaturateRotateComplex(In.Vi64(0), In.Vi64(7), 1));
        hash = Hash.Add(hash, Sve2.AddSaturateRotateComplex(In.Vi64(11), In.Vi64(18), 1));
        Check.Result(1168, "Sve2.AddSaturateRotateComplex(Vector<long>, Vector<long>, byte)", hash);
    }

    private static void M1169()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddSaturateRotateComplex(In.Vi8(0), In.Vi8(7), 1));
        hash = Hash.Add(hash, Sve2.AddSaturateRotateComplex(In.Vi8(11), In.Vi8(18), 1));
        Check.Result(1169, "Sve2.AddSaturateRotateComplex(Vector<sbyte>, Vector<sbyte>, byte)", hash);
    }

    private static void M1170()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddSaturateRotateComplex(In.Vi16(0), In.Vi16(7), 1));
        hash = Hash.Add(hash, Sve2.AddSaturateRotateComplex(In.Vi16(11), In.Vi16(18), 1));
        Check.Result(1170, "Sve2.AddSaturateRotateComplex(Vector<short>, Vector<short>, byte)", hash);
    }

    private static void M1171()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddWideningEven(In.Vu8(0), In.Vu8(7)));
        hash = Hash.Add(hash, Sve2.AddWideningEven(In.Vu8(11), In.Vu8(18)));
        Check.Result(1171, "Sve2.AddWideningEven(Vector<byte>, Vector<byte>)", hash);
    }

    private static void M1172()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddWideningEven(In.Vi32(0), In.Vi32(7)));
        hash = Hash.Add(hash, Sve2.AddWideningEven(In.Vi32(11), In.Vi32(18)));
        Check.Result(1172, "Sve2.AddWideningEven(Vector<int>, Vector<int>)", hash);
    }

    private static void M1173()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddWideningEven(In.Vi32(0), In.Vi16(7)));
        hash = Hash.Add(hash, Sve2.AddWideningEven(In.Vi32(11), In.Vi16(18)));
        Check.Result(1173, "Sve2.AddWideningEven(Vector<int>, Vector<short>)", hash);
    }

    private static void M1174()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddWideningEven(In.Vi64(0), In.Vi32(7)));
        hash = Hash.Add(hash, Sve2.AddWideningEven(In.Vi64(11), In.Vi32(18)));
        Check.Result(1174, "Sve2.AddWideningEven(Vector<long>, Vector<int>)", hash);
    }

    private static void M1175()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddWideningEven(In.Vi8(0), In.Vi8(7)));
        hash = Hash.Add(hash, Sve2.AddWideningEven(In.Vi8(11), In.Vi8(18)));
        Check.Result(1175, "Sve2.AddWideningEven(Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M1176()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddWideningEven(In.Vi16(0), In.Vi8(7)));
        hash = Hash.Add(hash, Sve2.AddWideningEven(In.Vi16(11), In.Vi8(18)));
        Check.Result(1176, "Sve2.AddWideningEven(Vector<short>, Vector<sbyte>)", hash);
    }

    private static void M1177()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddWideningEven(In.Vi16(0), In.Vi16(7)));
        hash = Hash.Add(hash, Sve2.AddWideningEven(In.Vi16(11), In.Vi16(18)));
        Check.Result(1177, "Sve2.AddWideningEven(Vector<short>, Vector<short>)", hash);
    }

    private static void M1178()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddWideningEven(In.Vu32(0), In.Vu32(7)));
        hash = Hash.Add(hash, Sve2.AddWideningEven(In.Vu32(11), In.Vu32(18)));
        Check.Result(1178, "Sve2.AddWideningEven(Vector<uint>, Vector<uint>)", hash);
    }

    private static void M1179()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddWideningEven(In.Vu32(0), In.Vu16(7)));
        hash = Hash.Add(hash, Sve2.AddWideningEven(In.Vu32(11), In.Vu16(18)));
        Check.Result(1179, "Sve2.AddWideningEven(Vector<uint>, Vector<ushort>)", hash);
    }

    private static void M1180()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddWideningEven(In.Vu64(0), In.Vu32(7)));
        hash = Hash.Add(hash, Sve2.AddWideningEven(In.Vu64(11), In.Vu32(18)));
        Check.Result(1180, "Sve2.AddWideningEven(Vector<ulong>, Vector<uint>)", hash);
    }

    private static void M1181()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddWideningEven(In.Vu16(0), In.Vu8(7)));
        hash = Hash.Add(hash, Sve2.AddWideningEven(In.Vu16(11), In.Vu8(18)));
        Check.Result(1181, "Sve2.AddWideningEven(Vector<ushort>, Vector<byte>)", hash);
    }

    private static void M1182()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddWideningEven(In.Vu16(0), In.Vu16(7)));
        hash = Hash.Add(hash, Sve2.AddWideningEven(In.Vu16(11), In.Vu16(18)));
        Check.Result(1182, "Sve2.AddWideningEven(Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M1183()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddWideningEvenOdd(In.Vi32(0), In.Vi32(7)));
        hash = Hash.Add(hash, Sve2.AddWideningEvenOdd(In.Vi32(11), In.Vi32(18)));
        Check.Result(1183, "Sve2.AddWideningEvenOdd(Vector<int>, Vector<int>)", hash);
    }

    private static void M1184()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddWideningEvenOdd(In.Vi8(0), In.Vi8(7)));
        hash = Hash.Add(hash, Sve2.AddWideningEvenOdd(In.Vi8(11), In.Vi8(18)));
        Check.Result(1184, "Sve2.AddWideningEvenOdd(Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M1185()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddWideningEvenOdd(In.Vi16(0), In.Vi16(7)));
        hash = Hash.Add(hash, Sve2.AddWideningEvenOdd(In.Vi16(11), In.Vi16(18)));
        Check.Result(1185, "Sve2.AddWideningEvenOdd(Vector<short>, Vector<short>)", hash);
    }

    private static void M1186()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddWideningOdd(In.Vu8(0), In.Vu8(7)));
        hash = Hash.Add(hash, Sve2.AddWideningOdd(In.Vu8(11), In.Vu8(18)));
        Check.Result(1186, "Sve2.AddWideningOdd(Vector<byte>, Vector<byte>)", hash);
    }

    private static void M1187()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddWideningOdd(In.Vi32(0), In.Vi32(7)));
        hash = Hash.Add(hash, Sve2.AddWideningOdd(In.Vi32(11), In.Vi32(18)));
        Check.Result(1187, "Sve2.AddWideningOdd(Vector<int>, Vector<int>)", hash);
    }

    private static void M1188()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddWideningOdd(In.Vi32(0), In.Vi16(7)));
        hash = Hash.Add(hash, Sve2.AddWideningOdd(In.Vi32(11), In.Vi16(18)));
        Check.Result(1188, "Sve2.AddWideningOdd(Vector<int>, Vector<short>)", hash);
    }

    private static void M1189()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddWideningOdd(In.Vi64(0), In.Vi32(7)));
        hash = Hash.Add(hash, Sve2.AddWideningOdd(In.Vi64(11), In.Vi32(18)));
        Check.Result(1189, "Sve2.AddWideningOdd(Vector<long>, Vector<int>)", hash);
    }

    private static void M1190()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddWideningOdd(In.Vi8(0), In.Vi8(7)));
        hash = Hash.Add(hash, Sve2.AddWideningOdd(In.Vi8(11), In.Vi8(18)));
        Check.Result(1190, "Sve2.AddWideningOdd(Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M1191()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddWideningOdd(In.Vi16(0), In.Vi8(7)));
        hash = Hash.Add(hash, Sve2.AddWideningOdd(In.Vi16(11), In.Vi8(18)));
        Check.Result(1191, "Sve2.AddWideningOdd(Vector<short>, Vector<sbyte>)", hash);
    }

    private static void M1192()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddWideningOdd(In.Vi16(0), In.Vi16(7)));
        hash = Hash.Add(hash, Sve2.AddWideningOdd(In.Vi16(11), In.Vi16(18)));
        Check.Result(1192, "Sve2.AddWideningOdd(Vector<short>, Vector<short>)", hash);
    }

    private static void M1193()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddWideningOdd(In.Vu32(0), In.Vu32(7)));
        hash = Hash.Add(hash, Sve2.AddWideningOdd(In.Vu32(11), In.Vu32(18)));
        Check.Result(1193, "Sve2.AddWideningOdd(Vector<uint>, Vector<uint>)", hash);
    }

    private static void M1194()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddWideningOdd(In.Vu32(0), In.Vu16(7)));
        hash = Hash.Add(hash, Sve2.AddWideningOdd(In.Vu32(11), In.Vu16(18)));
        Check.Result(1194, "Sve2.AddWideningOdd(Vector<uint>, Vector<ushort>)", hash);
    }

    private static void M1195()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddWideningOdd(In.Vu64(0), In.Vu32(7)));
        hash = Hash.Add(hash, Sve2.AddWideningOdd(In.Vu64(11), In.Vu32(18)));
        Check.Result(1195, "Sve2.AddWideningOdd(Vector<ulong>, Vector<uint>)", hash);
    }

    private static void M1196()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddWideningOdd(In.Vu16(0), In.Vu8(7)));
        hash = Hash.Add(hash, Sve2.AddWideningOdd(In.Vu16(11), In.Vu8(18)));
        Check.Result(1196, "Sve2.AddWideningOdd(Vector<ushort>, Vector<byte>)", hash);
    }

    private static void M1197()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.AddWideningOdd(In.Vu16(0), In.Vu16(7)));
        hash = Hash.Add(hash, Sve2.AddWideningOdd(In.Vu16(11), In.Vu16(18)));
        Check.Result(1197, "Sve2.AddWideningOdd(Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M1198()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.BitwiseClearXor(In.Vu8(0), In.Vu8(7), In.Masku8(10)));
        hash = Hash.Add(hash, Sve2.BitwiseClearXor(In.Vu8(11), In.Vu8(18), In.Masku8(26)));
        Check.Result(1198, "Sve2.BitwiseClearXor(Vector<byte>, Vector<byte>, Vector<byte>)", hash);
    }

    private static void M1199()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.BitwiseClearXor(In.Vi32(0), In.Vi32(7), In.Maski32(10)));
        hash = Hash.Add(hash, Sve2.BitwiseClearXor(In.Vi32(11), In.Vi32(18), In.Maski32(26)));
        Check.Result(1199, "Sve2.BitwiseClearXor(Vector<int>, Vector<int>, Vector<int>)", hash);
    }

    private static void M1200()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.BitwiseClearXor(In.Vi64(0), In.Vi64(7), In.Maski64(10)));
        hash = Hash.Add(hash, Sve2.BitwiseClearXor(In.Vi64(11), In.Vi64(18), In.Maski64(26)));
        Check.Result(1200, "Sve2.BitwiseClearXor(Vector<long>, Vector<long>, Vector<long>)", hash);
    }

    private static void M1201()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.BitwiseClearXor(In.Vi8(0), In.Vi8(7), In.Maski8(10)));
        hash = Hash.Add(hash, Sve2.BitwiseClearXor(In.Vi8(11), In.Vi8(18), In.Maski8(26)));
        Check.Result(1201, "Sve2.BitwiseClearXor(Vector<sbyte>, Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M1202()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.BitwiseClearXor(In.Vi16(0), In.Vi16(7), In.Maski16(10)));
        hash = Hash.Add(hash, Sve2.BitwiseClearXor(In.Vi16(11), In.Vi16(18), In.Maski16(26)));
        Check.Result(1202, "Sve2.BitwiseClearXor(Vector<short>, Vector<short>, Vector<short>)", hash);
    }

    private static void M1203()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.BitwiseClearXor(In.Vu32(0), In.Vu32(7), In.Masku32(10)));
        hash = Hash.Add(hash, Sve2.BitwiseClearXor(In.Vu32(11), In.Vu32(18), In.Masku32(26)));
        Check.Result(1203, "Sve2.BitwiseClearXor(Vector<uint>, Vector<uint>, Vector<uint>)", hash);
    }

    private static void M1204()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.BitwiseClearXor(In.Vu64(0), In.Vu64(7), In.Masku64(10)));
        hash = Hash.Add(hash, Sve2.BitwiseClearXor(In.Vu64(11), In.Vu64(18), In.Masku64(26)));
        Check.Result(1204, "Sve2.BitwiseClearXor(Vector<ulong>, Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M1205()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.BitwiseClearXor(In.Vu16(0), In.Vu16(7), In.Masku16(10)));
        hash = Hash.Add(hash, Sve2.BitwiseClearXor(In.Vu16(11), In.Vu16(18), In.Masku16(26)));
        Check.Result(1205, "Sve2.BitwiseClearXor(Vector<ushort>, Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M1206()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.BitwiseSelect(In.Vu8(0), In.Vu8(7), In.Vu8(14)));
        hash = Hash.Add(hash, Sve2.BitwiseSelect(In.Vu8(11), In.Vu8(18), In.Vu8(25)));
        Check.Result(1206, "Sve2.BitwiseSelect(Vector<byte>, Vector<byte>, Vector<byte>)", hash);
    }

    private static void M1207()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.BitwiseSelect(In.Vi32(0), In.Vi32(7), In.Vi32(14)));
        hash = Hash.Add(hash, Sve2.BitwiseSelect(In.Vi32(11), In.Vi32(18), In.Vi32(25)));
        Check.Result(1207, "Sve2.BitwiseSelect(Vector<int>, Vector<int>, Vector<int>)", hash);
    }

    private static void M1208()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.BitwiseSelect(In.Vi64(0), In.Vi64(7), In.Vi64(14)));
        hash = Hash.Add(hash, Sve2.BitwiseSelect(In.Vi64(11), In.Vi64(18), In.Vi64(25)));
        Check.Result(1208, "Sve2.BitwiseSelect(Vector<long>, Vector<long>, Vector<long>)", hash);
    }

    private static void M1209()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.BitwiseSelect(In.Vi8(0), In.Vi8(7), In.Vi8(14)));
        hash = Hash.Add(hash, Sve2.BitwiseSelect(In.Vi8(11), In.Vi8(18), In.Vi8(25)));
        Check.Result(1209, "Sve2.BitwiseSelect(Vector<sbyte>, Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M1210()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.BitwiseSelect(In.Vi16(0), In.Vi16(7), In.Vi16(14)));
        hash = Hash.Add(hash, Sve2.BitwiseSelect(In.Vi16(11), In.Vi16(18), In.Vi16(25)));
        Check.Result(1210, "Sve2.BitwiseSelect(Vector<short>, Vector<short>, Vector<short>)", hash);
    }

    private static void M1211()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.BitwiseSelect(In.Vu32(0), In.Vu32(7), In.Vu32(14)));
        hash = Hash.Add(hash, Sve2.BitwiseSelect(In.Vu32(11), In.Vu32(18), In.Vu32(25)));
        Check.Result(1211, "Sve2.BitwiseSelect(Vector<uint>, Vector<uint>, Vector<uint>)", hash);
    }

    private static void M1212()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.BitwiseSelect(In.Vu64(0), In.Vu64(7), In.Vu64(14)));
        hash = Hash.Add(hash, Sve2.BitwiseSelect(In.Vu64(11), In.Vu64(18), In.Vu64(25)));
        Check.Result(1212, "Sve2.BitwiseSelect(Vector<ulong>, Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M1213()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.BitwiseSelect(In.Vu16(0), In.Vu16(7), In.Vu16(14)));
        hash = Hash.Add(hash, Sve2.BitwiseSelect(In.Vu16(11), In.Vu16(18), In.Vu16(25)));
        Check.Result(1213, "Sve2.BitwiseSelect(Vector<ushort>, Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M1214()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.BitwiseSelectLeftInverted(In.Vu8(0), In.Vu8(7), In.Vu8(14)));
        hash = Hash.Add(hash, Sve2.BitwiseSelectLeftInverted(In.Vu8(11), In.Vu8(18), In.Vu8(25)));
        Check.Result(1214, "Sve2.BitwiseSelectLeftInverted(Vector<byte>, Vector<byte>, Vector<byte>)", hash);
    }

    private static void M1215()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.BitwiseSelectLeftInverted(In.Vi32(0), In.Vi32(7), In.Vi32(14)));
        hash = Hash.Add(hash, Sve2.BitwiseSelectLeftInverted(In.Vi32(11), In.Vi32(18), In.Vi32(25)));
        Check.Result(1215, "Sve2.BitwiseSelectLeftInverted(Vector<int>, Vector<int>, Vector<int>)", hash);
    }

    private static void M1216()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.BitwiseSelectLeftInverted(In.Vi64(0), In.Vi64(7), In.Vi64(14)));
        hash = Hash.Add(hash, Sve2.BitwiseSelectLeftInverted(In.Vi64(11), In.Vi64(18), In.Vi64(25)));
        Check.Result(1216, "Sve2.BitwiseSelectLeftInverted(Vector<long>, Vector<long>, Vector<long>)", hash);
    }

    private static void M1217()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.BitwiseSelectLeftInverted(In.Vi8(0), In.Vi8(7), In.Vi8(14)));
        hash = Hash.Add(hash, Sve2.BitwiseSelectLeftInverted(In.Vi8(11), In.Vi8(18), In.Vi8(25)));
        Check.Result(1217, "Sve2.BitwiseSelectLeftInverted(Vector<sbyte>, Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M1218()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.BitwiseSelectLeftInverted(In.Vi16(0), In.Vi16(7), In.Vi16(14)));
        hash = Hash.Add(hash, Sve2.BitwiseSelectLeftInverted(In.Vi16(11), In.Vi16(18), In.Vi16(25)));
        Check.Result(1218, "Sve2.BitwiseSelectLeftInverted(Vector<short>, Vector<short>, Vector<short>)", hash);
    }

    private static void M1219()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.BitwiseSelectLeftInverted(In.Vu32(0), In.Vu32(7), In.Vu32(14)));
        hash = Hash.Add(hash, Sve2.BitwiseSelectLeftInverted(In.Vu32(11), In.Vu32(18), In.Vu32(25)));
        Check.Result(1219, "Sve2.BitwiseSelectLeftInverted(Vector<uint>, Vector<uint>, Vector<uint>)", hash);
    }

    private static void M1220()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.BitwiseSelectLeftInverted(In.Vu64(0), In.Vu64(7), In.Vu64(14)));
        hash = Hash.Add(hash, Sve2.BitwiseSelectLeftInverted(In.Vu64(11), In.Vu64(18), In.Vu64(25)));
        Check.Result(1220, "Sve2.BitwiseSelectLeftInverted(Vector<ulong>, Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M1221()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.BitwiseSelectLeftInverted(In.Vu16(0), In.Vu16(7), In.Vu16(14)));
        hash = Hash.Add(hash, Sve2.BitwiseSelectLeftInverted(In.Vu16(11), In.Vu16(18), In.Vu16(25)));
        Check.Result(1221, "Sve2.BitwiseSelectLeftInverted(Vector<ushort>, Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M1222()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.BitwiseSelectRightInverted(In.Vu8(0), In.Vu8(7), In.Vu8(14)));
        hash = Hash.Add(hash, Sve2.BitwiseSelectRightInverted(In.Vu8(11), In.Vu8(18), In.Vu8(25)));
        Check.Result(1222, "Sve2.BitwiseSelectRightInverted(Vector<byte>, Vector<byte>, Vector<byte>)", hash);
    }

    private static void M1223()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.BitwiseSelectRightInverted(In.Vi32(0), In.Vi32(7), In.Vi32(14)));
        hash = Hash.Add(hash, Sve2.BitwiseSelectRightInverted(In.Vi32(11), In.Vi32(18), In.Vi32(25)));
        Check.Result(1223, "Sve2.BitwiseSelectRightInverted(Vector<int>, Vector<int>, Vector<int>)", hash);
    }

    private static void M1224()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.BitwiseSelectRightInverted(In.Vi64(0), In.Vi64(7), In.Vi64(14)));
        hash = Hash.Add(hash, Sve2.BitwiseSelectRightInverted(In.Vi64(11), In.Vi64(18), In.Vi64(25)));
        Check.Result(1224, "Sve2.BitwiseSelectRightInverted(Vector<long>, Vector<long>, Vector<long>)", hash);
    }

    private static void M1225()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.BitwiseSelectRightInverted(In.Vi8(0), In.Vi8(7), In.Vi8(14)));
        hash = Hash.Add(hash, Sve2.BitwiseSelectRightInverted(In.Vi8(11), In.Vi8(18), In.Vi8(25)));
        Check.Result(1225, "Sve2.BitwiseSelectRightInverted(Vector<sbyte>, Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M1226()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.BitwiseSelectRightInverted(In.Vi16(0), In.Vi16(7), In.Vi16(14)));
        hash = Hash.Add(hash, Sve2.BitwiseSelectRightInverted(In.Vi16(11), In.Vi16(18), In.Vi16(25)));
        Check.Result(1226, "Sve2.BitwiseSelectRightInverted(Vector<short>, Vector<short>, Vector<short>)", hash);
    }

    private static void M1227()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.BitwiseSelectRightInverted(In.Vu32(0), In.Vu32(7), In.Vu32(14)));
        hash = Hash.Add(hash, Sve2.BitwiseSelectRightInverted(In.Vu32(11), In.Vu32(18), In.Vu32(25)));
        Check.Result(1227, "Sve2.BitwiseSelectRightInverted(Vector<uint>, Vector<uint>, Vector<uint>)", hash);
    }

    private static void M1228()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.BitwiseSelectRightInverted(In.Vu64(0), In.Vu64(7), In.Vu64(14)));
        hash = Hash.Add(hash, Sve2.BitwiseSelectRightInverted(In.Vu64(11), In.Vu64(18), In.Vu64(25)));
        Check.Result(1228, "Sve2.BitwiseSelectRightInverted(Vector<ulong>, Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M1229()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.BitwiseSelectRightInverted(In.Vu16(0), In.Vu16(7), In.Vu16(14)));
        hash = Hash.Add(hash, Sve2.BitwiseSelectRightInverted(In.Vu16(11), In.Vu16(18), In.Vu16(25)));
        Check.Result(1229, "Sve2.BitwiseSelectRightInverted(Vector<ushort>, Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M1230()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ConvertToDoubleOdd(In.Vf32(0)));
        hash = Hash.Add(hash, Sve2.ConvertToDoubleOdd(In.Vf32(11)));
        Check.Result(1230, "Sve2.ConvertToDoubleOdd(Vector<float>)", hash);
    }

    private static void M1231()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ConvertToSingleEvenRoundToOdd(In.Vf64(0)));
        hash = Hash.Add(hash, Sve2.ConvertToSingleEvenRoundToOdd(In.Vf64(11)));
        Check.Result(1231, "Sve2.ConvertToSingleEvenRoundToOdd(Vector<double>)", hash);
    }

    private static void M1232()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ConvertToSingleOdd(In.Vf32(0), In.Vf64(7)));
        hash = Hash.Add(hash, Sve2.ConvertToSingleOdd(In.Vf32(11), In.Vf64(18)));
        Check.Result(1232, "Sve2.ConvertToSingleOdd(Vector<float>, Vector<double>)", hash);
    }

    private static void M1233()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ConvertToSingleOddRoundToOdd(In.Vf32(0), In.Vf64(7)));
        hash = Hash.Add(hash, Sve2.ConvertToSingleOddRoundToOdd(In.Vf32(11), In.Vf64(18)));
        Check.Result(1233, "Sve2.ConvertToSingleOddRoundToOdd(Vector<float>, Vector<double>)", hash);
    }

    private static void M1234()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CountMatchingElements(In.Maski32(0), In.Vi32(7), In.Vi32(14)));
        hash = Hash.Add(hash, Sve2.CountMatchingElements(In.Maski32(16), In.Vi32(18), In.Vi32(25)));
        Check.Result(1234, "Sve2.CountMatchingElements(Vector<int>, Vector<int>, Vector<int>)", hash);
    }

    private static void M1235()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CountMatchingElements(In.Maski64(0), In.Vi64(7), In.Vi64(14)));
        hash = Hash.Add(hash, Sve2.CountMatchingElements(In.Maski64(16), In.Vi64(18), In.Vi64(25)));
        Check.Result(1235, "Sve2.CountMatchingElements(Vector<long>, Vector<long>, Vector<long>)", hash);
    }

    private static void M1236()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CountMatchingElements(In.Masku32(0), In.Vu32(7), In.Vu32(14)));
        hash = Hash.Add(hash, Sve2.CountMatchingElements(In.Masku32(16), In.Vu32(18), In.Vu32(25)));
        Check.Result(1236, "Sve2.CountMatchingElements(Vector<uint>, Vector<uint>, Vector<uint>)", hash);
    }

    private static void M1237()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CountMatchingElements(In.Masku64(0), In.Vu64(7), In.Vu64(14)));
        hash = Hash.Add(hash, Sve2.CountMatchingElements(In.Masku64(16), In.Vu64(18), In.Vu64(25)));
        Check.Result(1237, "Sve2.CountMatchingElements(Vector<ulong>, Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M1238()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CountMatchingElementsIn128BitSegments(In.Vu8(0), In.Vu8(7)));
        hash = Hash.Add(hash, Sve2.CountMatchingElementsIn128BitSegments(In.Vu8(11), In.Vu8(18)));
        Check.Result(1238, "Sve2.CountMatchingElementsIn128BitSegments(Vector<byte>, Vector<byte>)", hash);
    }

    private static void M1239()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CountMatchingElementsIn128BitSegments(In.Vi8(0), In.Vi8(7)));
        hash = Hash.Add(hash, Sve2.CountMatchingElementsIn128BitSegments(In.Vi8(11), In.Vi8(18)));
        Check.Result(1239, "Sve2.CountMatchingElementsIn128BitSegments(Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M1240()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskByte(3, 9));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskByte(12, 5));
        Check.Result(1240, "Sve2.CreateWhileGreaterThanMaskByte(int, int)", hash);
    }

    private static void M1241()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskByte(3L, 9L));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskByte(12L, 5L));
        Check.Result(1241, "Sve2.CreateWhileGreaterThanMaskByte(long, long)", hash);
    }

    private static void M1242()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskByte(3U, 9U));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskByte(12U, 5U));
        Check.Result(1242, "Sve2.CreateWhileGreaterThanMaskByte(uint, uint)", hash);
    }

    private static void M1243()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskByte(3UL, 9UL));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskByte(12UL, 5UL));
        Check.Result(1243, "Sve2.CreateWhileGreaterThanMaskByte(ulong, ulong)", hash);
    }

    private static void M1244()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskDouble(3, 9));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskDouble(12, 5));
        Check.Result(1244, "Sve2.CreateWhileGreaterThanMaskDouble(int, int)", hash);
    }

    private static void M1245()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskDouble(3L, 9L));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskDouble(12L, 5L));
        Check.Result(1245, "Sve2.CreateWhileGreaterThanMaskDouble(long, long)", hash);
    }

    private static void M1246()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskDouble(3U, 9U));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskDouble(12U, 5U));
        Check.Result(1246, "Sve2.CreateWhileGreaterThanMaskDouble(uint, uint)", hash);
    }

    private static void M1247()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskDouble(3UL, 9UL));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskDouble(12UL, 5UL));
        Check.Result(1247, "Sve2.CreateWhileGreaterThanMaskDouble(ulong, ulong)", hash);
    }

    private static void M1248()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskInt16(3, 9));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskInt16(12, 5));
        Check.Result(1248, "Sve2.CreateWhileGreaterThanMaskInt16(int, int)", hash);
    }

    private static void M1249()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskInt16(3L, 9L));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskInt16(12L, 5L));
        Check.Result(1249, "Sve2.CreateWhileGreaterThanMaskInt16(long, long)", hash);
    }

    private static void M1250()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskInt16(3U, 9U));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskInt16(12U, 5U));
        Check.Result(1250, "Sve2.CreateWhileGreaterThanMaskInt16(uint, uint)", hash);
    }

    private static void M1251()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskInt16(3UL, 9UL));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskInt16(12UL, 5UL));
        Check.Result(1251, "Sve2.CreateWhileGreaterThanMaskInt16(ulong, ulong)", hash);
    }

    private static void M1252()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskInt32(3, 9));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskInt32(12, 5));
        Check.Result(1252, "Sve2.CreateWhileGreaterThanMaskInt32(int, int)", hash);
    }

    private static void M1253()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskInt32(3L, 9L));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskInt32(12L, 5L));
        Check.Result(1253, "Sve2.CreateWhileGreaterThanMaskInt32(long, long)", hash);
    }

    private static void M1254()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskInt32(3U, 9U));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskInt32(12U, 5U));
        Check.Result(1254, "Sve2.CreateWhileGreaterThanMaskInt32(uint, uint)", hash);
    }

    private static void M1255()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskInt32(3UL, 9UL));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskInt32(12UL, 5UL));
        Check.Result(1255, "Sve2.CreateWhileGreaterThanMaskInt32(ulong, ulong)", hash);
    }

    private static void M1256()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskInt64(3, 9));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskInt64(12, 5));
        Check.Result(1256, "Sve2.CreateWhileGreaterThanMaskInt64(int, int)", hash);
    }

    private static void M1257()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskInt64(3L, 9L));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskInt64(12L, 5L));
        Check.Result(1257, "Sve2.CreateWhileGreaterThanMaskInt64(long, long)", hash);
    }

    private static void M1258()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskInt64(3U, 9U));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskInt64(12U, 5U));
        Check.Result(1258, "Sve2.CreateWhileGreaterThanMaskInt64(uint, uint)", hash);
    }

    private static void M1259()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskInt64(3UL, 9UL));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskInt64(12UL, 5UL));
        Check.Result(1259, "Sve2.CreateWhileGreaterThanMaskInt64(ulong, ulong)", hash);
    }

    private static void M1260()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskSByte(3, 9));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskSByte(12, 5));
        Check.Result(1260, "Sve2.CreateWhileGreaterThanMaskSByte(int, int)", hash);
    }

    private static void M1261()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskSByte(3L, 9L));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskSByte(12L, 5L));
        Check.Result(1261, "Sve2.CreateWhileGreaterThanMaskSByte(long, long)", hash);
    }

    private static void M1262()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskSByte(3U, 9U));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskSByte(12U, 5U));
        Check.Result(1262, "Sve2.CreateWhileGreaterThanMaskSByte(uint, uint)", hash);
    }

    private static void M1263()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskSByte(3UL, 9UL));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskSByte(12UL, 5UL));
        Check.Result(1263, "Sve2.CreateWhileGreaterThanMaskSByte(ulong, ulong)", hash);
    }

    private static void M1264()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskSingle(3, 9));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskSingle(12, 5));
        Check.Result(1264, "Sve2.CreateWhileGreaterThanMaskSingle(int, int)", hash);
    }

    private static void M1265()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskSingle(3L, 9L));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskSingle(12L, 5L));
        Check.Result(1265, "Sve2.CreateWhileGreaterThanMaskSingle(long, long)", hash);
    }

    private static void M1266()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskSingle(3U, 9U));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskSingle(12U, 5U));
        Check.Result(1266, "Sve2.CreateWhileGreaterThanMaskSingle(uint, uint)", hash);
    }

    private static void M1267()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskSingle(3UL, 9UL));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskSingle(12UL, 5UL));
        Check.Result(1267, "Sve2.CreateWhileGreaterThanMaskSingle(ulong, ulong)", hash);
    }

    private static void M1268()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskUInt16(3, 9));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskUInt16(12, 5));
        Check.Result(1268, "Sve2.CreateWhileGreaterThanMaskUInt16(int, int)", hash);
    }

    private static void M1269()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskUInt16(3L, 9L));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskUInt16(12L, 5L));
        Check.Result(1269, "Sve2.CreateWhileGreaterThanMaskUInt16(long, long)", hash);
    }

    private static void M1270()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskUInt16(3U, 9U));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskUInt16(12U, 5U));
        Check.Result(1270, "Sve2.CreateWhileGreaterThanMaskUInt16(uint, uint)", hash);
    }

    private static void M1271()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskUInt16(3UL, 9UL));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskUInt16(12UL, 5UL));
        Check.Result(1271, "Sve2.CreateWhileGreaterThanMaskUInt16(ulong, ulong)", hash);
    }

    private static void M1272()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskUInt32(3, 9));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskUInt32(12, 5));
        Check.Result(1272, "Sve2.CreateWhileGreaterThanMaskUInt32(int, int)", hash);
    }

    private static void M1273()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskUInt32(3L, 9L));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskUInt32(12L, 5L));
        Check.Result(1273, "Sve2.CreateWhileGreaterThanMaskUInt32(long, long)", hash);
    }

    private static void M1274()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskUInt32(3U, 9U));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskUInt32(12U, 5U));
        Check.Result(1274, "Sve2.CreateWhileGreaterThanMaskUInt32(uint, uint)", hash);
    }

    private static void M1275()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskUInt32(3UL, 9UL));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskUInt32(12UL, 5UL));
        Check.Result(1275, "Sve2.CreateWhileGreaterThanMaskUInt32(ulong, ulong)", hash);
    }

    private static void M1276()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskUInt64(3, 9));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskUInt64(12, 5));
        Check.Result(1276, "Sve2.CreateWhileGreaterThanMaskUInt64(int, int)", hash);
    }

    private static void M1277()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskUInt64(3L, 9L));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskUInt64(12L, 5L));
        Check.Result(1277, "Sve2.CreateWhileGreaterThanMaskUInt64(long, long)", hash);
    }

    private static void M1278()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskUInt64(3U, 9U));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskUInt64(12U, 5U));
        Check.Result(1278, "Sve2.CreateWhileGreaterThanMaskUInt64(uint, uint)", hash);
    }

    private static void M1279()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskUInt64(3UL, 9UL));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanMaskUInt64(12UL, 5UL));
        Check.Result(1279, "Sve2.CreateWhileGreaterThanMaskUInt64(ulong, ulong)", hash);
    }

    private static void M1280()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskByte(3, 9));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskByte(12, 5));
        Check.Result(1280, "Sve2.CreateWhileGreaterThanOrEqualMaskByte(int, int)", hash);
    }

    private static void M1281()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskByte(3L, 9L));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskByte(12L, 5L));
        Check.Result(1281, "Sve2.CreateWhileGreaterThanOrEqualMaskByte(long, long)", hash);
    }

    private static void M1282()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskByte(3U, 9U));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskByte(12U, 5U));
        Check.Result(1282, "Sve2.CreateWhileGreaterThanOrEqualMaskByte(uint, uint)", hash);
    }

    private static void M1283()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskByte(3UL, 9UL));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskByte(12UL, 5UL));
        Check.Result(1283, "Sve2.CreateWhileGreaterThanOrEqualMaskByte(ulong, ulong)", hash);
    }

    private static void M1284()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskDouble(3, 9));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskDouble(12, 5));
        Check.Result(1284, "Sve2.CreateWhileGreaterThanOrEqualMaskDouble(int, int)", hash);
    }

    private static void M1285()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskDouble(3L, 9L));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskDouble(12L, 5L));
        Check.Result(1285, "Sve2.CreateWhileGreaterThanOrEqualMaskDouble(long, long)", hash);
    }

    private static void M1286()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskDouble(3U, 9U));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskDouble(12U, 5U));
        Check.Result(1286, "Sve2.CreateWhileGreaterThanOrEqualMaskDouble(uint, uint)", hash);
    }

    private static void M1287()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskDouble(3UL, 9UL));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskDouble(12UL, 5UL));
        Check.Result(1287, "Sve2.CreateWhileGreaterThanOrEqualMaskDouble(ulong, ulong)", hash);
    }

    private static void M1288()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskInt16(3, 9));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskInt16(12, 5));
        Check.Result(1288, "Sve2.CreateWhileGreaterThanOrEqualMaskInt16(int, int)", hash);
    }

    private static void M1289()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskInt16(3L, 9L));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskInt16(12L, 5L));
        Check.Result(1289, "Sve2.CreateWhileGreaterThanOrEqualMaskInt16(long, long)", hash);
    }

    private static void M1290()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskInt16(3U, 9U));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskInt16(12U, 5U));
        Check.Result(1290, "Sve2.CreateWhileGreaterThanOrEqualMaskInt16(uint, uint)", hash);
    }

    private static void M1291()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskInt16(3UL, 9UL));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskInt16(12UL, 5UL));
        Check.Result(1291, "Sve2.CreateWhileGreaterThanOrEqualMaskInt16(ulong, ulong)", hash);
    }

    private static void M1292()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskInt32(3, 9));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskInt32(12, 5));
        Check.Result(1292, "Sve2.CreateWhileGreaterThanOrEqualMaskInt32(int, int)", hash);
    }

    private static void M1293()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskInt32(3L, 9L));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskInt32(12L, 5L));
        Check.Result(1293, "Sve2.CreateWhileGreaterThanOrEqualMaskInt32(long, long)", hash);
    }

    private static void M1294()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskInt32(3U, 9U));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskInt32(12U, 5U));
        Check.Result(1294, "Sve2.CreateWhileGreaterThanOrEqualMaskInt32(uint, uint)", hash);
    }

    private static void M1295()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskInt32(3UL, 9UL));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskInt32(12UL, 5UL));
        Check.Result(1295, "Sve2.CreateWhileGreaterThanOrEqualMaskInt32(ulong, ulong)", hash);
    }

    private static void M1296()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskInt64(3, 9));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskInt64(12, 5));
        Check.Result(1296, "Sve2.CreateWhileGreaterThanOrEqualMaskInt64(int, int)", hash);
    }

    private static void M1297()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskInt64(3L, 9L));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskInt64(12L, 5L));
        Check.Result(1297, "Sve2.CreateWhileGreaterThanOrEqualMaskInt64(long, long)", hash);
    }

    private static void M1298()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskInt64(3U, 9U));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskInt64(12U, 5U));
        Check.Result(1298, "Sve2.CreateWhileGreaterThanOrEqualMaskInt64(uint, uint)", hash);
    }

    private static void M1299()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskInt64(3UL, 9UL));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskInt64(12UL, 5UL));
        Check.Result(1299, "Sve2.CreateWhileGreaterThanOrEqualMaskInt64(ulong, ulong)", hash);
    }

    private static void M1300()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskSByte(3, 9));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskSByte(12, 5));
        Check.Result(1300, "Sve2.CreateWhileGreaterThanOrEqualMaskSByte(int, int)", hash);
    }

    private static void M1301()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskSByte(3L, 9L));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskSByte(12L, 5L));
        Check.Result(1301, "Sve2.CreateWhileGreaterThanOrEqualMaskSByte(long, long)", hash);
    }

    private static void M1302()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskSByte(3U, 9U));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskSByte(12U, 5U));
        Check.Result(1302, "Sve2.CreateWhileGreaterThanOrEqualMaskSByte(uint, uint)", hash);
    }

    private static void M1303()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskSByte(3UL, 9UL));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskSByte(12UL, 5UL));
        Check.Result(1303, "Sve2.CreateWhileGreaterThanOrEqualMaskSByte(ulong, ulong)", hash);
    }

    private static void M1304()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskSingle(3, 9));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskSingle(12, 5));
        Check.Result(1304, "Sve2.CreateWhileGreaterThanOrEqualMaskSingle(int, int)", hash);
    }

    private static void M1305()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskSingle(3L, 9L));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskSingle(12L, 5L));
        Check.Result(1305, "Sve2.CreateWhileGreaterThanOrEqualMaskSingle(long, long)", hash);
    }

    private static void M1306()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskSingle(3U, 9U));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskSingle(12U, 5U));
        Check.Result(1306, "Sve2.CreateWhileGreaterThanOrEqualMaskSingle(uint, uint)", hash);
    }

    private static void M1307()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskSingle(3UL, 9UL));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskSingle(12UL, 5UL));
        Check.Result(1307, "Sve2.CreateWhileGreaterThanOrEqualMaskSingle(ulong, ulong)", hash);
    }

    private static void M1308()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskUInt16(3, 9));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskUInt16(12, 5));
        Check.Result(1308, "Sve2.CreateWhileGreaterThanOrEqualMaskUInt16(int, int)", hash);
    }

    private static void M1309()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskUInt16(3L, 9L));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskUInt16(12L, 5L));
        Check.Result(1309, "Sve2.CreateWhileGreaterThanOrEqualMaskUInt16(long, long)", hash);
    }

    private static void M1310()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskUInt16(3U, 9U));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskUInt16(12U, 5U));
        Check.Result(1310, "Sve2.CreateWhileGreaterThanOrEqualMaskUInt16(uint, uint)", hash);
    }

    private static void M1311()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskUInt16(3UL, 9UL));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskUInt16(12UL, 5UL));
        Check.Result(1311, "Sve2.CreateWhileGreaterThanOrEqualMaskUInt16(ulong, ulong)", hash);
    }

    private static void M1312()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskUInt32(3, 9));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskUInt32(12, 5));
        Check.Result(1312, "Sve2.CreateWhileGreaterThanOrEqualMaskUInt32(int, int)", hash);
    }

    private static void M1313()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskUInt32(3L, 9L));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskUInt32(12L, 5L));
        Check.Result(1313, "Sve2.CreateWhileGreaterThanOrEqualMaskUInt32(long, long)", hash);
    }

    private static void M1314()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskUInt32(3U, 9U));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskUInt32(12U, 5U));
        Check.Result(1314, "Sve2.CreateWhileGreaterThanOrEqualMaskUInt32(uint, uint)", hash);
    }

    private static void M1315()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskUInt32(3UL, 9UL));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskUInt32(12UL, 5UL));
        Check.Result(1315, "Sve2.CreateWhileGreaterThanOrEqualMaskUInt32(ulong, ulong)", hash);
    }

    private static void M1316()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskUInt64(3, 9));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskUInt64(12, 5));
        Check.Result(1316, "Sve2.CreateWhileGreaterThanOrEqualMaskUInt64(int, int)", hash);
    }

    private static void M1317()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskUInt64(3L, 9L));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskUInt64(12L, 5L));
        Check.Result(1317, "Sve2.CreateWhileGreaterThanOrEqualMaskUInt64(long, long)", hash);
    }

    private static void M1318()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskUInt64(3U, 9U));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskUInt64(12U, 5U));
        Check.Result(1318, "Sve2.CreateWhileGreaterThanOrEqualMaskUInt64(uint, uint)", hash);
    }

    private static void M1319()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskUInt64(3UL, 9UL));
        hash = Hash.Add(hash, Sve2.CreateWhileGreaterThanOrEqualMaskUInt64(12UL, 5UL));
        Check.Result(1319, "Sve2.CreateWhileGreaterThanOrEqualMaskUInt64(ulong, ulong)", hash);
    }

    private static void M1320()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.DotProductRotateComplex(In.Vi32(0), In.Vi8(7), In.Vi8(14), 3));
        hash = Hash.Add(hash, Sve2.DotProductRotateComplex(In.Vi32(11), In.Vi8(18), In.Vi8(25), 1));
        Check.Result(1320, "Sve2.DotProductRotateComplex(Vector<int>, Vector<sbyte>, Vector<sbyte>, byte)", hash);
    }

    private static void M1321()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.DotProductRotateComplex(In.Vi64(0), In.Vi16(7), In.Vi16(14), 3));
        hash = Hash.Add(hash, Sve2.DotProductRotateComplex(In.Vi64(11), In.Vi16(18), In.Vi16(25), 1));
        Check.Result(1321, "Sve2.DotProductRotateComplex(Vector<long>, Vector<short>, Vector<short>, byte)", hash);
    }

    private static void M1322()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.DotProductRotateComplexBySelectedIndex(In.Vi32(0), In.Vi8(7), In.Vi8(14), 1, 3));
        hash = Hash.Add(hash, Sve2.DotProductRotateComplexBySelectedIndex(In.Vi32(11), In.Vi8(18), In.Vi8(25), 1, 1));
        Check.Result(1322, "Sve2.DotProductRotateComplexBySelectedIndex(Vector<int>, Vector<sbyte>, Vector<sbyte>, byte, byte)", hash);
    }

    private static void M1323()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.DotProductRotateComplexBySelectedIndex(In.Vi64(0), In.Vi16(7), In.Vi16(14), 0, 3));
        hash = Hash.Add(hash, Sve2.DotProductRotateComplexBySelectedIndex(In.Vi64(11), In.Vi16(18), In.Vi16(25), 0, 1));
        Check.Result(1323, "Sve2.DotProductRotateComplexBySelectedIndex(Vector<long>, Vector<short>, Vector<short>, byte, byte)", hash);
    }

    private static void M1324()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.FusedAddHalving(In.Vu8(0), In.Vu8(7)));
        hash = Hash.Add(hash, Sve2.FusedAddHalving(In.Vu8(11), In.Vu8(18)));
        Check.Result(1324, "Sve2.FusedAddHalving(Vector<byte>, Vector<byte>)", hash);
    }

    private static void M1325()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.FusedAddHalving(In.Vi32(0), In.Vi32(7)));
        hash = Hash.Add(hash, Sve2.FusedAddHalving(In.Vi32(11), In.Vi32(18)));
        Check.Result(1325, "Sve2.FusedAddHalving(Vector<int>, Vector<int>)", hash);
    }

    private static void M1326()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.FusedAddHalving(In.Vi64(0), In.Vi64(7)));
        hash = Hash.Add(hash, Sve2.FusedAddHalving(In.Vi64(11), In.Vi64(18)));
        Check.Result(1326, "Sve2.FusedAddHalving(Vector<long>, Vector<long>)", hash);
    }

    private static void M1327()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.FusedAddHalving(In.Vi8(0), In.Vi8(7)));
        hash = Hash.Add(hash, Sve2.FusedAddHalving(In.Vi8(11), In.Vi8(18)));
        Check.Result(1327, "Sve2.FusedAddHalving(Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M1328()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.FusedAddHalving(In.Vi16(0), In.Vi16(7)));
        hash = Hash.Add(hash, Sve2.FusedAddHalving(In.Vi16(11), In.Vi16(18)));
        Check.Result(1328, "Sve2.FusedAddHalving(Vector<short>, Vector<short>)", hash);
    }

    private static void M1329()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.FusedAddHalving(In.Vu32(0), In.Vu32(7)));
        hash = Hash.Add(hash, Sve2.FusedAddHalving(In.Vu32(11), In.Vu32(18)));
        Check.Result(1329, "Sve2.FusedAddHalving(Vector<uint>, Vector<uint>)", hash);
    }

    private static void M1330()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.FusedAddHalving(In.Vu64(0), In.Vu64(7)));
        hash = Hash.Add(hash, Sve2.FusedAddHalving(In.Vu64(11), In.Vu64(18)));
        Check.Result(1330, "Sve2.FusedAddHalving(Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M1331()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.FusedAddHalving(In.Vu16(0), In.Vu16(7)));
        hash = Hash.Add(hash, Sve2.FusedAddHalving(In.Vu16(11), In.Vu16(18)));
        Check.Result(1331, "Sve2.FusedAddHalving(Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M1332()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.FusedAddRoundedHalving(In.Vu8(0), In.Vu8(7)));
        hash = Hash.Add(hash, Sve2.FusedAddRoundedHalving(In.Vu8(11), In.Vu8(18)));
        Check.Result(1332, "Sve2.FusedAddRoundedHalving(Vector<byte>, Vector<byte>)", hash);
    }

    private static void M1333()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.FusedAddRoundedHalving(In.Vi32(0), In.Vi32(7)));
        hash = Hash.Add(hash, Sve2.FusedAddRoundedHalving(In.Vi32(11), In.Vi32(18)));
        Check.Result(1333, "Sve2.FusedAddRoundedHalving(Vector<int>, Vector<int>)", hash);
    }

    private static void M1334()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.FusedAddRoundedHalving(In.Vi64(0), In.Vi64(7)));
        hash = Hash.Add(hash, Sve2.FusedAddRoundedHalving(In.Vi64(11), In.Vi64(18)));
        Check.Result(1334, "Sve2.FusedAddRoundedHalving(Vector<long>, Vector<long>)", hash);
    }

    private static void M1335()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.FusedAddRoundedHalving(In.Vi8(0), In.Vi8(7)));
        hash = Hash.Add(hash, Sve2.FusedAddRoundedHalving(In.Vi8(11), In.Vi8(18)));
        Check.Result(1335, "Sve2.FusedAddRoundedHalving(Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M1336()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.FusedAddRoundedHalving(In.Vi16(0), In.Vi16(7)));
        hash = Hash.Add(hash, Sve2.FusedAddRoundedHalving(In.Vi16(11), In.Vi16(18)));
        Check.Result(1336, "Sve2.FusedAddRoundedHalving(Vector<short>, Vector<short>)", hash);
    }

    private static void M1337()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.FusedAddRoundedHalving(In.Vu32(0), In.Vu32(7)));
        hash = Hash.Add(hash, Sve2.FusedAddRoundedHalving(In.Vu32(11), In.Vu32(18)));
        Check.Result(1337, "Sve2.FusedAddRoundedHalving(Vector<uint>, Vector<uint>)", hash);
    }

    private static void M1338()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.FusedAddRoundedHalving(In.Vu64(0), In.Vu64(7)));
        hash = Hash.Add(hash, Sve2.FusedAddRoundedHalving(In.Vu64(11), In.Vu64(18)));
        Check.Result(1338, "Sve2.FusedAddRoundedHalving(Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M1339()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.FusedAddRoundedHalving(In.Vu16(0), In.Vu16(7)));
        hash = Hash.Add(hash, Sve2.FusedAddRoundedHalving(In.Vu16(11), In.Vu16(18)));
        Check.Result(1339, "Sve2.FusedAddRoundedHalving(Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M1340()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.FusedSubtractHalving(In.Vu8(0), In.Vu8(7)));
        hash = Hash.Add(hash, Sve2.FusedSubtractHalving(In.Vu8(11), In.Vu8(18)));
        Check.Result(1340, "Sve2.FusedSubtractHalving(Vector<byte>, Vector<byte>)", hash);
    }

    private static void M1341()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.FusedSubtractHalving(In.Vi32(0), In.Vi32(7)));
        hash = Hash.Add(hash, Sve2.FusedSubtractHalving(In.Vi32(11), In.Vi32(18)));
        Check.Result(1341, "Sve2.FusedSubtractHalving(Vector<int>, Vector<int>)", hash);
    }

    private static void M1342()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.FusedSubtractHalving(In.Vi64(0), In.Vi64(7)));
        hash = Hash.Add(hash, Sve2.FusedSubtractHalving(In.Vi64(11), In.Vi64(18)));
        Check.Result(1342, "Sve2.FusedSubtractHalving(Vector<long>, Vector<long>)", hash);
    }

    private static void M1343()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.FusedSubtractHalving(In.Vi8(0), In.Vi8(7)));
        hash = Hash.Add(hash, Sve2.FusedSubtractHalving(In.Vi8(11), In.Vi8(18)));
        Check.Result(1343, "Sve2.FusedSubtractHalving(Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M1344()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.FusedSubtractHalving(In.Vi16(0), In.Vi16(7)));
        hash = Hash.Add(hash, Sve2.FusedSubtractHalving(In.Vi16(11), In.Vi16(18)));
        Check.Result(1344, "Sve2.FusedSubtractHalving(Vector<short>, Vector<short>)", hash);
    }

    private static void M1345()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.FusedSubtractHalving(In.Vu32(0), In.Vu32(7)));
        hash = Hash.Add(hash, Sve2.FusedSubtractHalving(In.Vu32(11), In.Vu32(18)));
        Check.Result(1345, "Sve2.FusedSubtractHalving(Vector<uint>, Vector<uint>)", hash);
    }

    private static void M1346()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.FusedSubtractHalving(In.Vu64(0), In.Vu64(7)));
        hash = Hash.Add(hash, Sve2.FusedSubtractHalving(In.Vu64(11), In.Vu64(18)));
        Check.Result(1346, "Sve2.FusedSubtractHalving(Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M1347()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.FusedSubtractHalving(In.Vu16(0), In.Vu16(7)));
        hash = Hash.Add(hash, Sve2.FusedSubtractHalving(In.Vu16(11), In.Vu16(18)));
        Check.Result(1347, "Sve2.FusedSubtractHalving(Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M1348()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.InterleavingXorEvenOdd(In.Vu8(0), In.Vu8(7), In.Vu8(14)));
        hash = Hash.Add(hash, Sve2.InterleavingXorEvenOdd(In.Vu8(11), In.Vu8(18), In.Vu8(25)));
        Check.Result(1348, "Sve2.InterleavingXorEvenOdd(Vector<byte>, Vector<byte>, Vector<byte>)", hash);
    }

    private static void M1349()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.InterleavingXorEvenOdd(In.Vi32(0), In.Vi32(7), In.Vi32(14)));
        hash = Hash.Add(hash, Sve2.InterleavingXorEvenOdd(In.Vi32(11), In.Vi32(18), In.Vi32(25)));
        Check.Result(1349, "Sve2.InterleavingXorEvenOdd(Vector<int>, Vector<int>, Vector<int>)", hash);
    }

    private static void M1350()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.InterleavingXorEvenOdd(In.Vi64(0), In.Vi64(7), In.Vi64(14)));
        hash = Hash.Add(hash, Sve2.InterleavingXorEvenOdd(In.Vi64(11), In.Vi64(18), In.Vi64(25)));
        Check.Result(1350, "Sve2.InterleavingXorEvenOdd(Vector<long>, Vector<long>, Vector<long>)", hash);
    }

    private static void M1351()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.InterleavingXorEvenOdd(In.Vi8(0), In.Vi8(7), In.Vi8(14)));
        hash = Hash.Add(hash, Sve2.InterleavingXorEvenOdd(In.Vi8(11), In.Vi8(18), In.Vi8(25)));
        Check.Result(1351, "Sve2.InterleavingXorEvenOdd(Vector<sbyte>, Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M1352()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.InterleavingXorEvenOdd(In.Vi16(0), In.Vi16(7), In.Vi16(14)));
        hash = Hash.Add(hash, Sve2.InterleavingXorEvenOdd(In.Vi16(11), In.Vi16(18), In.Vi16(25)));
        Check.Result(1352, "Sve2.InterleavingXorEvenOdd(Vector<short>, Vector<short>, Vector<short>)", hash);
    }

    private static void M1353()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.InterleavingXorEvenOdd(In.Vu32(0), In.Vu32(7), In.Vu32(14)));
        hash = Hash.Add(hash, Sve2.InterleavingXorEvenOdd(In.Vu32(11), In.Vu32(18), In.Vu32(25)));
        Check.Result(1353, "Sve2.InterleavingXorEvenOdd(Vector<uint>, Vector<uint>, Vector<uint>)", hash);
    }

    private static void M1354()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.InterleavingXorEvenOdd(In.Vu64(0), In.Vu64(7), In.Vu64(14)));
        hash = Hash.Add(hash, Sve2.InterleavingXorEvenOdd(In.Vu64(11), In.Vu64(18), In.Vu64(25)));
        Check.Result(1354, "Sve2.InterleavingXorEvenOdd(Vector<ulong>, Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M1355()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.InterleavingXorEvenOdd(In.Vu16(0), In.Vu16(7), In.Vu16(14)));
        hash = Hash.Add(hash, Sve2.InterleavingXorEvenOdd(In.Vu16(11), In.Vu16(18), In.Vu16(25)));
        Check.Result(1355, "Sve2.InterleavingXorEvenOdd(Vector<ushort>, Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M1356()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.InterleavingXorOddEven(In.Vu8(0), In.Vu8(7), In.Vu8(14)));
        hash = Hash.Add(hash, Sve2.InterleavingXorOddEven(In.Vu8(11), In.Vu8(18), In.Vu8(25)));
        Check.Result(1356, "Sve2.InterleavingXorOddEven(Vector<byte>, Vector<byte>, Vector<byte>)", hash);
    }

    private static void M1357()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.InterleavingXorOddEven(In.Vi32(0), In.Vi32(7), In.Vi32(14)));
        hash = Hash.Add(hash, Sve2.InterleavingXorOddEven(In.Vi32(11), In.Vi32(18), In.Vi32(25)));
        Check.Result(1357, "Sve2.InterleavingXorOddEven(Vector<int>, Vector<int>, Vector<int>)", hash);
    }

    private static void M1358()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.InterleavingXorOddEven(In.Vi64(0), In.Vi64(7), In.Vi64(14)));
        hash = Hash.Add(hash, Sve2.InterleavingXorOddEven(In.Vi64(11), In.Vi64(18), In.Vi64(25)));
        Check.Result(1358, "Sve2.InterleavingXorOddEven(Vector<long>, Vector<long>, Vector<long>)", hash);
    }

    private static void M1359()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.InterleavingXorOddEven(In.Vi8(0), In.Vi8(7), In.Vi8(14)));
        hash = Hash.Add(hash, Sve2.InterleavingXorOddEven(In.Vi8(11), In.Vi8(18), In.Vi8(25)));
        Check.Result(1359, "Sve2.InterleavingXorOddEven(Vector<sbyte>, Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M1360()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.InterleavingXorOddEven(In.Vi16(0), In.Vi16(7), In.Vi16(14)));
        hash = Hash.Add(hash, Sve2.InterleavingXorOddEven(In.Vi16(11), In.Vi16(18), In.Vi16(25)));
        Check.Result(1360, "Sve2.InterleavingXorOddEven(Vector<short>, Vector<short>, Vector<short>)", hash);
    }

    private static void M1361()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.InterleavingXorOddEven(In.Vu32(0), In.Vu32(7), In.Vu32(14)));
        hash = Hash.Add(hash, Sve2.InterleavingXorOddEven(In.Vu32(11), In.Vu32(18), In.Vu32(25)));
        Check.Result(1361, "Sve2.InterleavingXorOddEven(Vector<uint>, Vector<uint>, Vector<uint>)", hash);
    }

    private static void M1362()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.InterleavingXorOddEven(In.Vu64(0), In.Vu64(7), In.Vu64(14)));
        hash = Hash.Add(hash, Sve2.InterleavingXorOddEven(In.Vu64(11), In.Vu64(18), In.Vu64(25)));
        Check.Result(1362, "Sve2.InterleavingXorOddEven(Vector<ulong>, Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M1363()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.InterleavingXorOddEven(In.Vu16(0), In.Vu16(7), In.Vu16(14)));
        hash = Hash.Add(hash, Sve2.InterleavingXorOddEven(In.Vu16(11), In.Vu16(18), In.Vu16(25)));
        Check.Result(1363, "Sve2.InterleavingXorOddEven(Vector<ushort>, Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M1364()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.Log2(In.Vf64(0)));
        hash = Hash.Add(hash, Sve2.Log2(In.Vf64(11)));
        Check.Result(1364, "Sve2.Log2(Vector<double>)", hash);
    }

    private static void M1365()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.Log2(In.Vf32(0)));
        hash = Hash.Add(hash, Sve2.Log2(In.Vf32(11)));
        Check.Result(1365, "Sve2.Log2(Vector<float>)", hash);
    }

    private static void M1366()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.Match(In.Masku8(0), In.Vu8(7), In.Vu8(14)));
        hash = Hash.Add(hash, Sve2.Match(In.Masku8(16), In.Vu8(18), In.Vu8(25)));
        Check.Result(1366, "Sve2.Match(Vector<byte>, Vector<byte>, Vector<byte>)", hash);
    }

    private static void M1367()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.Match(In.Maski8(0), In.Vi8(7), In.Vi8(14)));
        hash = Hash.Add(hash, Sve2.Match(In.Maski8(16), In.Vi8(18), In.Vi8(25)));
        Check.Result(1367, "Sve2.Match(Vector<sbyte>, Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M1368()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.Match(In.Maski16(0), In.Vi16(7), In.Vi16(14)));
        hash = Hash.Add(hash, Sve2.Match(In.Maski16(16), In.Vi16(18), In.Vi16(25)));
        Check.Result(1368, "Sve2.Match(Vector<short>, Vector<short>, Vector<short>)", hash);
    }

    private static void M1369()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.Match(In.Masku16(0), In.Vu16(7), In.Vu16(14)));
        hash = Hash.Add(hash, Sve2.Match(In.Masku16(16), In.Vu16(18), In.Vu16(25)));
        Check.Result(1369, "Sve2.Match(Vector<ushort>, Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M1370()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MaxNumberPairwise(In.Vf64(0), In.Vf64(7)));
        hash = Hash.Add(hash, Sve2.MaxNumberPairwise(In.Vf64(11), In.Vf64(18)));
        Check.Result(1370, "Sve2.MaxNumberPairwise(Vector<double>, Vector<double>)", hash);
    }

    private static void M1371()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MaxNumberPairwise(In.Vf32(0), In.Vf32(7)));
        hash = Hash.Add(hash, Sve2.MaxNumberPairwise(In.Vf32(11), In.Vf32(18)));
        Check.Result(1371, "Sve2.MaxNumberPairwise(Vector<float>, Vector<float>)", hash);
    }

    private static void M1372()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MaxPairwise(In.Vu8(0), In.Vu8(7)));
        hash = Hash.Add(hash, Sve2.MaxPairwise(In.Vu8(11), In.Vu8(18)));
        Check.Result(1372, "Sve2.MaxPairwise(Vector<byte>, Vector<byte>)", hash);
    }

    private static void M1373()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MaxPairwise(In.Vf64(0), In.Vf64(7)));
        hash = Hash.Add(hash, Sve2.MaxPairwise(In.Vf64(11), In.Vf64(18)));
        Check.Result(1373, "Sve2.MaxPairwise(Vector<double>, Vector<double>)", hash);
    }

    private static void M1374()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MaxPairwise(In.Vf32(0), In.Vf32(7)));
        hash = Hash.Add(hash, Sve2.MaxPairwise(In.Vf32(11), In.Vf32(18)));
        Check.Result(1374, "Sve2.MaxPairwise(Vector<float>, Vector<float>)", hash);
    }

    private static void M1375()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MaxPairwise(In.Vi32(0), In.Vi32(7)));
        hash = Hash.Add(hash, Sve2.MaxPairwise(In.Vi32(11), In.Vi32(18)));
        Check.Result(1375, "Sve2.MaxPairwise(Vector<int>, Vector<int>)", hash);
    }

    private static void M1376()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MaxPairwise(In.Vi64(0), In.Vi64(7)));
        hash = Hash.Add(hash, Sve2.MaxPairwise(In.Vi64(11), In.Vi64(18)));
        Check.Result(1376, "Sve2.MaxPairwise(Vector<long>, Vector<long>)", hash);
    }

    private static void M1377()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MaxPairwise(In.Vi8(0), In.Vi8(7)));
        hash = Hash.Add(hash, Sve2.MaxPairwise(In.Vi8(11), In.Vi8(18)));
        Check.Result(1377, "Sve2.MaxPairwise(Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M1378()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MaxPairwise(In.Vi16(0), In.Vi16(7)));
        hash = Hash.Add(hash, Sve2.MaxPairwise(In.Vi16(11), In.Vi16(18)));
        Check.Result(1378, "Sve2.MaxPairwise(Vector<short>, Vector<short>)", hash);
    }

    private static void M1379()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MaxPairwise(In.Vu32(0), In.Vu32(7)));
        hash = Hash.Add(hash, Sve2.MaxPairwise(In.Vu32(11), In.Vu32(18)));
        Check.Result(1379, "Sve2.MaxPairwise(Vector<uint>, Vector<uint>)", hash);
    }

    private static void M1380()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MaxPairwise(In.Vu64(0), In.Vu64(7)));
        hash = Hash.Add(hash, Sve2.MaxPairwise(In.Vu64(11), In.Vu64(18)));
        Check.Result(1380, "Sve2.MaxPairwise(Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M1381()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MaxPairwise(In.Vu16(0), In.Vu16(7)));
        hash = Hash.Add(hash, Sve2.MaxPairwise(In.Vu16(11), In.Vu16(18)));
        Check.Result(1381, "Sve2.MaxPairwise(Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M1382()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MinNumberPairwise(In.Vf64(0), In.Vf64(7)));
        hash = Hash.Add(hash, Sve2.MinNumberPairwise(In.Vf64(11), In.Vf64(18)));
        Check.Result(1382, "Sve2.MinNumberPairwise(Vector<double>, Vector<double>)", hash);
    }

    private static void M1383()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MinNumberPairwise(In.Vf32(0), In.Vf32(7)));
        hash = Hash.Add(hash, Sve2.MinNumberPairwise(In.Vf32(11), In.Vf32(18)));
        Check.Result(1383, "Sve2.MinNumberPairwise(Vector<float>, Vector<float>)", hash);
    }

    private static void M1384()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MinPairwise(In.Vu8(0), In.Vu8(7)));
        hash = Hash.Add(hash, Sve2.MinPairwise(In.Vu8(11), In.Vu8(18)));
        Check.Result(1384, "Sve2.MinPairwise(Vector<byte>, Vector<byte>)", hash);
    }

    private static void M1385()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MinPairwise(In.Vf64(0), In.Vf64(7)));
        hash = Hash.Add(hash, Sve2.MinPairwise(In.Vf64(11), In.Vf64(18)));
        Check.Result(1385, "Sve2.MinPairwise(Vector<double>, Vector<double>)", hash);
    }

    private static void M1386()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MinPairwise(In.Vf32(0), In.Vf32(7)));
        hash = Hash.Add(hash, Sve2.MinPairwise(In.Vf32(11), In.Vf32(18)));
        Check.Result(1386, "Sve2.MinPairwise(Vector<float>, Vector<float>)", hash);
    }

    private static void M1387()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MinPairwise(In.Vi32(0), In.Vi32(7)));
        hash = Hash.Add(hash, Sve2.MinPairwise(In.Vi32(11), In.Vi32(18)));
        Check.Result(1387, "Sve2.MinPairwise(Vector<int>, Vector<int>)", hash);
    }

    private static void M1388()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MinPairwise(In.Vi64(0), In.Vi64(7)));
        hash = Hash.Add(hash, Sve2.MinPairwise(In.Vi64(11), In.Vi64(18)));
        Check.Result(1388, "Sve2.MinPairwise(Vector<long>, Vector<long>)", hash);
    }

    private static void M1389()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MinPairwise(In.Vi8(0), In.Vi8(7)));
        hash = Hash.Add(hash, Sve2.MinPairwise(In.Vi8(11), In.Vi8(18)));
        Check.Result(1389, "Sve2.MinPairwise(Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M1390()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MinPairwise(In.Vi16(0), In.Vi16(7)));
        hash = Hash.Add(hash, Sve2.MinPairwise(In.Vi16(11), In.Vi16(18)));
        Check.Result(1390, "Sve2.MinPairwise(Vector<short>, Vector<short>)", hash);
    }

    private static void M1391()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MinPairwise(In.Vu32(0), In.Vu32(7)));
        hash = Hash.Add(hash, Sve2.MinPairwise(In.Vu32(11), In.Vu32(18)));
        Check.Result(1391, "Sve2.MinPairwise(Vector<uint>, Vector<uint>)", hash);
    }

    private static void M1392()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MinPairwise(In.Vu64(0), In.Vu64(7)));
        hash = Hash.Add(hash, Sve2.MinPairwise(In.Vu64(11), In.Vu64(18)));
        Check.Result(1392, "Sve2.MinPairwise(Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M1393()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MinPairwise(In.Vu16(0), In.Vu16(7)));
        hash = Hash.Add(hash, Sve2.MinPairwise(In.Vu16(11), In.Vu16(18)));
        Check.Result(1393, "Sve2.MinPairwise(Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M1394()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyAddBySelectedScalar(In.Vi32(0), In.Vi32(7), In.Vi32(14), 3));
        hash = Hash.Add(hash, Sve2.MultiplyAddBySelectedScalar(In.Vi32(11), In.Vi32(18), In.Vi32(25), 1));
        Check.Result(1394, "Sve2.MultiplyAddBySelectedScalar(Vector<int>, Vector<int>, Vector<int>, byte)", hash);
    }

    private static void M1395()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyAddBySelectedScalar(In.Vi64(0), In.Vi64(7), In.Vi64(14), 1));
        hash = Hash.Add(hash, Sve2.MultiplyAddBySelectedScalar(In.Vi64(11), In.Vi64(18), In.Vi64(25), 1));
        Check.Result(1395, "Sve2.MultiplyAddBySelectedScalar(Vector<long>, Vector<long>, Vector<long>, byte)", hash);
    }

    private static void M1396()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyAddBySelectedScalar(In.Vi16(0), In.Vi16(7), In.Vi16(14), 7));
        hash = Hash.Add(hash, Sve2.MultiplyAddBySelectedScalar(In.Vi16(11), In.Vi16(18), In.Vi16(25), 1));
        Check.Result(1396, "Sve2.MultiplyAddBySelectedScalar(Vector<short>, Vector<short>, Vector<short>, byte)", hash);
    }

    private static void M1397()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyAddBySelectedScalar(In.Vu32(0), In.Vu32(7), In.Vu32(14), 3));
        hash = Hash.Add(hash, Sve2.MultiplyAddBySelectedScalar(In.Vu32(11), In.Vu32(18), In.Vu32(25), 1));
        Check.Result(1397, "Sve2.MultiplyAddBySelectedScalar(Vector<uint>, Vector<uint>, Vector<uint>, byte)", hash);
    }

    private static void M1398()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyAddBySelectedScalar(In.Vu64(0), In.Vu64(7), In.Vu64(14), 1));
        hash = Hash.Add(hash, Sve2.MultiplyAddBySelectedScalar(In.Vu64(11), In.Vu64(18), In.Vu64(25), 1));
        Check.Result(1398, "Sve2.MultiplyAddBySelectedScalar(Vector<ulong>, Vector<ulong>, Vector<ulong>, byte)", hash);
    }

    private static void M1399()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyAddBySelectedScalar(In.Vu16(0), In.Vu16(7), In.Vu16(14), 7));
        hash = Hash.Add(hash, Sve2.MultiplyAddBySelectedScalar(In.Vu16(11), In.Vu16(18), In.Vu16(25), 1));
        Check.Result(1399, "Sve2.MultiplyAddBySelectedScalar(Vector<ushort>, Vector<ushort>, Vector<ushort>, byte)", hash);
    }

    private static void M1400()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyAddRotateComplex(In.Vu8(0), In.Vu8(7), In.Vu8(14), 3));
        hash = Hash.Add(hash, Sve2.MultiplyAddRotateComplex(In.Vu8(11), In.Vu8(18), In.Vu8(25), 1));
        Check.Result(1400, "Sve2.MultiplyAddRotateComplex(Vector<byte>, Vector<byte>, Vector<byte>, byte)", hash);
    }

    private static void M1401()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyAddRotateComplex(In.Vi32(0), In.Vi32(7), In.Vi32(14), 3));
        hash = Hash.Add(hash, Sve2.MultiplyAddRotateComplex(In.Vi32(11), In.Vi32(18), In.Vi32(25), 1));
        Check.Result(1401, "Sve2.MultiplyAddRotateComplex(Vector<int>, Vector<int>, Vector<int>, byte)", hash);
    }

    private static void M1402()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyAddRotateComplex(In.Vi64(0), In.Vi64(7), In.Vi64(14), 3));
        hash = Hash.Add(hash, Sve2.MultiplyAddRotateComplex(In.Vi64(11), In.Vi64(18), In.Vi64(25), 1));
        Check.Result(1402, "Sve2.MultiplyAddRotateComplex(Vector<long>, Vector<long>, Vector<long>, byte)", hash);
    }

    private static void M1403()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyAddRotateComplex(In.Vi8(0), In.Vi8(7), In.Vi8(14), 3));
        hash = Hash.Add(hash, Sve2.MultiplyAddRotateComplex(In.Vi8(11), In.Vi8(18), In.Vi8(25), 1));
        Check.Result(1403, "Sve2.MultiplyAddRotateComplex(Vector<sbyte>, Vector<sbyte>, Vector<sbyte>, byte)", hash);
    }

    private static void M1404()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyAddRotateComplex(In.Vi16(0), In.Vi16(7), In.Vi16(14), 3));
        hash = Hash.Add(hash, Sve2.MultiplyAddRotateComplex(In.Vi16(11), In.Vi16(18), In.Vi16(25), 1));
        Check.Result(1404, "Sve2.MultiplyAddRotateComplex(Vector<short>, Vector<short>, Vector<short>, byte)", hash);
    }

    private static void M1405()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyAddRotateComplex(In.Vu32(0), In.Vu32(7), In.Vu32(14), 3));
        hash = Hash.Add(hash, Sve2.MultiplyAddRotateComplex(In.Vu32(11), In.Vu32(18), In.Vu32(25), 1));
        Check.Result(1405, "Sve2.MultiplyAddRotateComplex(Vector<uint>, Vector<uint>, Vector<uint>, byte)", hash);
    }

    private static void M1406()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyAddRotateComplex(In.Vu64(0), In.Vu64(7), In.Vu64(14), 3));
        hash = Hash.Add(hash, Sve2.MultiplyAddRotateComplex(In.Vu64(11), In.Vu64(18), In.Vu64(25), 1));
        Check.Result(1406, "Sve2.MultiplyAddRotateComplex(Vector<ulong>, Vector<ulong>, Vector<ulong>, byte)", hash);
    }

    private static void M1407()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyAddRotateComplex(In.Vu16(0), In.Vu16(7), In.Vu16(14), 3));
        hash = Hash.Add(hash, Sve2.MultiplyAddRotateComplex(In.Vu16(11), In.Vu16(18), In.Vu16(25), 1));
        Check.Result(1407, "Sve2.MultiplyAddRotateComplex(Vector<ushort>, Vector<ushort>, Vector<ushort>, byte)", hash);
    }

    private static void M1408()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyAddRotateComplexBySelectedScalar(In.Vi32(0), In.Vi32(7), In.Vi32(14), 1, 3));
        hash = Hash.Add(hash, Sve2.MultiplyAddRotateComplexBySelectedScalar(In.Vi32(11), In.Vi32(18), In.Vi32(25), 1, 1));
        Check.Result(1408, "Sve2.MultiplyAddRotateComplexBySelectedScalar(Vector<int>, Vector<int>, Vector<int>, byte, byte)", hash);
    }

    private static void M1409()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyAddRotateComplexBySelectedScalar(In.Vi16(0), In.Vi16(7), In.Vi16(14), 3, 3));
        hash = Hash.Add(hash, Sve2.MultiplyAddRotateComplexBySelectedScalar(In.Vi16(11), In.Vi16(18), In.Vi16(25), 1, 1));
        Check.Result(1409, "Sve2.MultiplyAddRotateComplexBySelectedScalar(Vector<short>, Vector<short>, Vector<short>, byte, byte)", hash);
    }

    private static void M1410()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyAddRotateComplexBySelectedScalar(In.Vu32(0), In.Vu32(7), In.Vu32(14), 1, 3));
        hash = Hash.Add(hash, Sve2.MultiplyAddRotateComplexBySelectedScalar(In.Vu32(11), In.Vu32(18), In.Vu32(25), 1, 1));
        Check.Result(1410, "Sve2.MultiplyAddRotateComplexBySelectedScalar(Vector<uint>, Vector<uint>, Vector<uint>, byte, byte)", hash);
    }

    private static void M1411()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyAddRotateComplexBySelectedScalar(In.Vu16(0), In.Vu16(7), In.Vu16(14), 3, 3));
        hash = Hash.Add(hash, Sve2.MultiplyAddRotateComplexBySelectedScalar(In.Vu16(11), In.Vu16(18), In.Vu16(25), 1, 1));
        Check.Result(1411, "Sve2.MultiplyAddRotateComplexBySelectedScalar(Vector<ushort>, Vector<ushort>, Vector<ushort>, byte, byte)", hash);
    }

    private static void M1412()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyAddRoundedDoublingSaturateHighRotateComplex(In.Vi32(0), In.Vi32(7), In.Vi32(14), 3));
        hash = Hash.Add(hash, Sve2.MultiplyAddRoundedDoublingSaturateHighRotateComplex(In.Vi32(11), In.Vi32(18), In.Vi32(25), 1));
        Check.Result(1412, "Sve2.MultiplyAddRoundedDoublingSaturateHighRotateComplex(Vector<int>, Vector<int>, Vector<int>, byte)", hash);
    }

    private static void M1413()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyAddRoundedDoublingSaturateHighRotateComplex(In.Vi64(0), In.Vi64(7), In.Vi64(14), 3));
        hash = Hash.Add(hash, Sve2.MultiplyAddRoundedDoublingSaturateHighRotateComplex(In.Vi64(11), In.Vi64(18), In.Vi64(25), 1));
        Check.Result(1413, "Sve2.MultiplyAddRoundedDoublingSaturateHighRotateComplex(Vector<long>, Vector<long>, Vector<long>, byte)", hash);
    }

    private static void M1414()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyAddRoundedDoublingSaturateHighRotateComplex(In.Vi8(0), In.Vi8(7), In.Vi8(14), 3));
        hash = Hash.Add(hash, Sve2.MultiplyAddRoundedDoublingSaturateHighRotateComplex(In.Vi8(11), In.Vi8(18), In.Vi8(25), 1));
        Check.Result(1414, "Sve2.MultiplyAddRoundedDoublingSaturateHighRotateComplex(Vector<sbyte>, Vector<sbyte>, Vector<sbyte>, byte)", hash);
    }

    private static void M1415()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyAddRoundedDoublingSaturateHighRotateComplex(In.Vi16(0), In.Vi16(7), In.Vi16(14), 3));
        hash = Hash.Add(hash, Sve2.MultiplyAddRoundedDoublingSaturateHighRotateComplex(In.Vi16(11), In.Vi16(18), In.Vi16(25), 1));
        Check.Result(1415, "Sve2.MultiplyAddRoundedDoublingSaturateHighRotateComplex(Vector<short>, Vector<short>, Vector<short>, byte)", hash);
    }

    private static void M1416()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyAddRoundedDoublingSaturateHighRotateComplexBySelectedScalar(In.Vi32(0), In.Vi32(7), In.Vi32(14), 1, 3));
        hash = Hash.Add(hash, Sve2.MultiplyAddRoundedDoublingSaturateHighRotateComplexBySelectedScalar(In.Vi32(11), In.Vi32(18), In.Vi32(25), 1, 1));
        Check.Result(1416, "Sve2.MultiplyAddRoundedDoublingSaturateHighRotateComplexBySelectedScalar(Vector<int>, Vector<int>, Vector<int>, byte, byte)", hash);
    }

    private static void M1417()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyAddRoundedDoublingSaturateHighRotateComplexBySelectedScalar(In.Vi16(0), In.Vi16(7), In.Vi16(14), 3, 3));
        hash = Hash.Add(hash, Sve2.MultiplyAddRoundedDoublingSaturateHighRotateComplexBySelectedScalar(In.Vi16(11), In.Vi16(18), In.Vi16(25), 1, 1));
        Check.Result(1417, "Sve2.MultiplyAddRoundedDoublingSaturateHighRotateComplexBySelectedScalar(Vector<short>, Vector<short>, Vector<short>, byte, byte)", hash);
    }

    private static void M1418()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyBySelectedScalar(In.Vi32(0), In.Vi32(7), 3));
        hash = Hash.Add(hash, Sve2.MultiplyBySelectedScalar(In.Vi32(11), In.Vi32(18), 1));
        Check.Result(1418, "Sve2.MultiplyBySelectedScalar(Vector<int>, Vector<int>, byte)", hash);
    }

    private static void M1419()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyBySelectedScalar(In.Vi64(0), In.Vi64(7), 1));
        hash = Hash.Add(hash, Sve2.MultiplyBySelectedScalar(In.Vi64(11), In.Vi64(18), 1));
        Check.Result(1419, "Sve2.MultiplyBySelectedScalar(Vector<long>, Vector<long>, byte)", hash);
    }

    private static void M1420()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyBySelectedScalar(In.Vi16(0), In.Vi16(7), 7));
        hash = Hash.Add(hash, Sve2.MultiplyBySelectedScalar(In.Vi16(11), In.Vi16(18), 1));
        Check.Result(1420, "Sve2.MultiplyBySelectedScalar(Vector<short>, Vector<short>, byte)", hash);
    }

    private static void M1421()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyBySelectedScalar(In.Vu32(0), In.Vu32(7), 3));
        hash = Hash.Add(hash, Sve2.MultiplyBySelectedScalar(In.Vu32(11), In.Vu32(18), 1));
        Check.Result(1421, "Sve2.MultiplyBySelectedScalar(Vector<uint>, Vector<uint>, byte)", hash);
    }

    private static void M1422()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyBySelectedScalar(In.Vu64(0), In.Vu64(7), 1));
        hash = Hash.Add(hash, Sve2.MultiplyBySelectedScalar(In.Vu64(11), In.Vu64(18), 1));
        Check.Result(1422, "Sve2.MultiplyBySelectedScalar(Vector<ulong>, Vector<ulong>, byte)", hash);
    }

    private static void M1423()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyBySelectedScalar(In.Vu16(0), In.Vu16(7), 7));
        hash = Hash.Add(hash, Sve2.MultiplyBySelectedScalar(In.Vu16(11), In.Vu16(18), 1));
        Check.Result(1423, "Sve2.MultiplyBySelectedScalar(Vector<ushort>, Vector<ushort>, byte)", hash);
    }

    private static void M1424()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyBySelectedScalarWideningEven(In.Vi32(0), In.Vi32(7), 3));
        hash = Hash.Add(hash, Sve2.MultiplyBySelectedScalarWideningEven(In.Vi32(11), In.Vi32(18), 1));
        Check.Result(1424, "Sve2.MultiplyBySelectedScalarWideningEven(Vector<int>, Vector<int>, byte)", hash);
    }

    private static void M1425()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyBySelectedScalarWideningEven(In.Vi16(0), In.Vi16(7), 7));
        hash = Hash.Add(hash, Sve2.MultiplyBySelectedScalarWideningEven(In.Vi16(11), In.Vi16(18), 1));
        Check.Result(1425, "Sve2.MultiplyBySelectedScalarWideningEven(Vector<short>, Vector<short>, byte)", hash);
    }

    private static void M1426()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyBySelectedScalarWideningEven(In.Vu32(0), In.Vu32(7), 3));
        hash = Hash.Add(hash, Sve2.MultiplyBySelectedScalarWideningEven(In.Vu32(11), In.Vu32(18), 1));
        Check.Result(1426, "Sve2.MultiplyBySelectedScalarWideningEven(Vector<uint>, Vector<uint>, byte)", hash);
    }

    private static void M1427()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyBySelectedScalarWideningEven(In.Vu16(0), In.Vu16(7), 7));
        hash = Hash.Add(hash, Sve2.MultiplyBySelectedScalarWideningEven(In.Vu16(11), In.Vu16(18), 1));
        Check.Result(1427, "Sve2.MultiplyBySelectedScalarWideningEven(Vector<ushort>, Vector<ushort>, byte)", hash);
    }

    private static void M1428()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyBySelectedScalarWideningEvenAndAdd(In.Vi32(0), In.Vi16(7), In.Vi16(14), 7));
        hash = Hash.Add(hash, Sve2.MultiplyBySelectedScalarWideningEvenAndAdd(In.Vi32(11), In.Vi16(18), In.Vi16(25), 1));
        Check.Result(1428, "Sve2.MultiplyBySelectedScalarWideningEvenAndAdd(Vector<int>, Vector<short>, Vector<short>, byte)", hash);
    }

    private static void M1429()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyBySelectedScalarWideningEvenAndAdd(In.Vi64(0), In.Vi32(7), In.Vi32(14), 3));
        hash = Hash.Add(hash, Sve2.MultiplyBySelectedScalarWideningEvenAndAdd(In.Vi64(11), In.Vi32(18), In.Vi32(25), 1));
        Check.Result(1429, "Sve2.MultiplyBySelectedScalarWideningEvenAndAdd(Vector<long>, Vector<int>, Vector<int>, byte)", hash);
    }

    private static void M1430()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyBySelectedScalarWideningEvenAndAdd(In.Vu32(0), In.Vu16(7), In.Vu16(14), 7));
        hash = Hash.Add(hash, Sve2.MultiplyBySelectedScalarWideningEvenAndAdd(In.Vu32(11), In.Vu16(18), In.Vu16(25), 1));
        Check.Result(1430, "Sve2.MultiplyBySelectedScalarWideningEvenAndAdd(Vector<uint>, Vector<ushort>, Vector<ushort>, byte)", hash);
    }

    private static void M1431()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyBySelectedScalarWideningEvenAndAdd(In.Vu64(0), In.Vu32(7), In.Vu32(14), 3));
        hash = Hash.Add(hash, Sve2.MultiplyBySelectedScalarWideningEvenAndAdd(In.Vu64(11), In.Vu32(18), In.Vu32(25), 1));
        Check.Result(1431, "Sve2.MultiplyBySelectedScalarWideningEvenAndAdd(Vector<ulong>, Vector<uint>, Vector<uint>, byte)", hash);
    }

    private static void M1432()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyBySelectedScalarWideningEvenAndSubtract(In.Vi32(0), In.Vi16(7), In.Vi16(14), 7));
        hash = Hash.Add(hash, Sve2.MultiplyBySelectedScalarWideningEvenAndSubtract(In.Vi32(11), In.Vi16(18), In.Vi16(25), 1));
        Check.Result(1432, "Sve2.MultiplyBySelectedScalarWideningEvenAndSubtract(Vector<int>, Vector<short>, Vector<short>, byte)", hash);
    }

    private static void M1433()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyBySelectedScalarWideningEvenAndSubtract(In.Vi64(0), In.Vi32(7), In.Vi32(14), 3));
        hash = Hash.Add(hash, Sve2.MultiplyBySelectedScalarWideningEvenAndSubtract(In.Vi64(11), In.Vi32(18), In.Vi32(25), 1));
        Check.Result(1433, "Sve2.MultiplyBySelectedScalarWideningEvenAndSubtract(Vector<long>, Vector<int>, Vector<int>, byte)", hash);
    }

    private static void M1434()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyBySelectedScalarWideningEvenAndSubtract(In.Vu32(0), In.Vu16(7), In.Vu16(14), 7));
        hash = Hash.Add(hash, Sve2.MultiplyBySelectedScalarWideningEvenAndSubtract(In.Vu32(11), In.Vu16(18), In.Vu16(25), 1));
        Check.Result(1434, "Sve2.MultiplyBySelectedScalarWideningEvenAndSubtract(Vector<uint>, Vector<ushort>, Vector<ushort>, byte)", hash);
    }

    private static void M1435()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyBySelectedScalarWideningEvenAndSubtract(In.Vu64(0), In.Vu32(7), In.Vu32(14), 3));
        hash = Hash.Add(hash, Sve2.MultiplyBySelectedScalarWideningEvenAndSubtract(In.Vu64(11), In.Vu32(18), In.Vu32(25), 1));
        Check.Result(1435, "Sve2.MultiplyBySelectedScalarWideningEvenAndSubtract(Vector<ulong>, Vector<uint>, Vector<uint>, byte)", hash);
    }

    private static void M1436()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyBySelectedScalarWideningOdd(In.Vi32(0), In.Vi32(7), 3));
        hash = Hash.Add(hash, Sve2.MultiplyBySelectedScalarWideningOdd(In.Vi32(11), In.Vi32(18), 1));
        Check.Result(1436, "Sve2.MultiplyBySelectedScalarWideningOdd(Vector<int>, Vector<int>, byte)", hash);
    }

    private static void M1437()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyBySelectedScalarWideningOdd(In.Vi16(0), In.Vi16(7), 7));
        hash = Hash.Add(hash, Sve2.MultiplyBySelectedScalarWideningOdd(In.Vi16(11), In.Vi16(18), 1));
        Check.Result(1437, "Sve2.MultiplyBySelectedScalarWideningOdd(Vector<short>, Vector<short>, byte)", hash);
    }

    private static void M1438()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyBySelectedScalarWideningOdd(In.Vu32(0), In.Vu32(7), 3));
        hash = Hash.Add(hash, Sve2.MultiplyBySelectedScalarWideningOdd(In.Vu32(11), In.Vu32(18), 1));
        Check.Result(1438, "Sve2.MultiplyBySelectedScalarWideningOdd(Vector<uint>, Vector<uint>, byte)", hash);
    }

    private static void M1439()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyBySelectedScalarWideningOdd(In.Vu16(0), In.Vu16(7), 7));
        hash = Hash.Add(hash, Sve2.MultiplyBySelectedScalarWideningOdd(In.Vu16(11), In.Vu16(18), 1));
        Check.Result(1439, "Sve2.MultiplyBySelectedScalarWideningOdd(Vector<ushort>, Vector<ushort>, byte)", hash);
    }

    private static void M1440()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyBySelectedScalarWideningOddAndAdd(In.Vi32(0), In.Vi16(7), In.Vi16(14), 7));
        hash = Hash.Add(hash, Sve2.MultiplyBySelectedScalarWideningOddAndAdd(In.Vi32(11), In.Vi16(18), In.Vi16(25), 1));
        Check.Result(1440, "Sve2.MultiplyBySelectedScalarWideningOddAndAdd(Vector<int>, Vector<short>, Vector<short>, byte)", hash);
    }

    private static void M1441()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyBySelectedScalarWideningOddAndAdd(In.Vi64(0), In.Vi32(7), In.Vi32(14), 3));
        hash = Hash.Add(hash, Sve2.MultiplyBySelectedScalarWideningOddAndAdd(In.Vi64(11), In.Vi32(18), In.Vi32(25), 1));
        Check.Result(1441, "Sve2.MultiplyBySelectedScalarWideningOddAndAdd(Vector<long>, Vector<int>, Vector<int>, byte)", hash);
    }

    private static void M1442()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyBySelectedScalarWideningOddAndAdd(In.Vu32(0), In.Vu16(7), In.Vu16(14), 7));
        hash = Hash.Add(hash, Sve2.MultiplyBySelectedScalarWideningOddAndAdd(In.Vu32(11), In.Vu16(18), In.Vu16(25), 1));
        Check.Result(1442, "Sve2.MultiplyBySelectedScalarWideningOddAndAdd(Vector<uint>, Vector<ushort>, Vector<ushort>, byte)", hash);
    }

    private static void M1443()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyBySelectedScalarWideningOddAndAdd(In.Vu64(0), In.Vu32(7), In.Vu32(14), 3));
        hash = Hash.Add(hash, Sve2.MultiplyBySelectedScalarWideningOddAndAdd(In.Vu64(11), In.Vu32(18), In.Vu32(25), 1));
        Check.Result(1443, "Sve2.MultiplyBySelectedScalarWideningOddAndAdd(Vector<ulong>, Vector<uint>, Vector<uint>, byte)", hash);
    }

    private static void M1444()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyBySelectedScalarWideningOddAndSubtract(In.Vi32(0), In.Vi16(7), In.Vi16(14), 7));
        hash = Hash.Add(hash, Sve2.MultiplyBySelectedScalarWideningOddAndSubtract(In.Vi32(11), In.Vi16(18), In.Vi16(25), 1));
        Check.Result(1444, "Sve2.MultiplyBySelectedScalarWideningOddAndSubtract(Vector<int>, Vector<short>, Vector<short>, byte)", hash);
    }

    private static void M1445()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyBySelectedScalarWideningOddAndSubtract(In.Vi64(0), In.Vi32(7), In.Vi32(14), 3));
        hash = Hash.Add(hash, Sve2.MultiplyBySelectedScalarWideningOddAndSubtract(In.Vi64(11), In.Vi32(18), In.Vi32(25), 1));
        Check.Result(1445, "Sve2.MultiplyBySelectedScalarWideningOddAndSubtract(Vector<long>, Vector<int>, Vector<int>, byte)", hash);
    }

    private static void M1446()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyBySelectedScalarWideningOddAndSubtract(In.Vu32(0), In.Vu16(7), In.Vu16(14), 7));
        hash = Hash.Add(hash, Sve2.MultiplyBySelectedScalarWideningOddAndSubtract(In.Vu32(11), In.Vu16(18), In.Vu16(25), 1));
        Check.Result(1446, "Sve2.MultiplyBySelectedScalarWideningOddAndSubtract(Vector<uint>, Vector<ushort>, Vector<ushort>, byte)", hash);
    }

    private static void M1447()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyBySelectedScalarWideningOddAndSubtract(In.Vu64(0), In.Vu32(7), In.Vu32(14), 3));
        hash = Hash.Add(hash, Sve2.MultiplyBySelectedScalarWideningOddAndSubtract(In.Vu64(11), In.Vu32(18), In.Vu32(25), 1));
        Check.Result(1447, "Sve2.MultiplyBySelectedScalarWideningOddAndSubtract(Vector<ulong>, Vector<uint>, Vector<uint>, byte)", hash);
    }

    private static void M1448()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyDoublingBySelectedScalarSaturateHigh(In.Vi32(0), In.Vi32(7), 3));
        hash = Hash.Add(hash, Sve2.MultiplyDoublingBySelectedScalarSaturateHigh(In.Vi32(11), In.Vi32(18), 1));
        Check.Result(1448, "Sve2.MultiplyDoublingBySelectedScalarSaturateHigh(Vector<int>, Vector<int>, byte)", hash);
    }

    private static void M1449()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyDoublingBySelectedScalarSaturateHigh(In.Vi64(0), In.Vi64(7), 1));
        hash = Hash.Add(hash, Sve2.MultiplyDoublingBySelectedScalarSaturateHigh(In.Vi64(11), In.Vi64(18), 1));
        Check.Result(1449, "Sve2.MultiplyDoublingBySelectedScalarSaturateHigh(Vector<long>, Vector<long>, byte)", hash);
    }

    private static void M1450()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyDoublingBySelectedScalarSaturateHigh(In.Vi16(0), In.Vi16(7), 7));
        hash = Hash.Add(hash, Sve2.MultiplyDoublingBySelectedScalarSaturateHigh(In.Vi16(11), In.Vi16(18), 1));
        Check.Result(1450, "Sve2.MultiplyDoublingBySelectedScalarSaturateHigh(Vector<short>, Vector<short>, byte)", hash);
    }

    private static void M1451()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyDoublingSaturateHigh(In.Vi32(0), In.Vi32(7)));
        hash = Hash.Add(hash, Sve2.MultiplyDoublingSaturateHigh(In.Vi32(11), In.Vi32(18)));
        Check.Result(1451, "Sve2.MultiplyDoublingSaturateHigh(Vector<int>, Vector<int>)", hash);
    }

    private static void M1452()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyDoublingSaturateHigh(In.Vi64(0), In.Vi64(7)));
        hash = Hash.Add(hash, Sve2.MultiplyDoublingSaturateHigh(In.Vi64(11), In.Vi64(18)));
        Check.Result(1452, "Sve2.MultiplyDoublingSaturateHigh(Vector<long>, Vector<long>)", hash);
    }

    private static void M1453()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyDoublingSaturateHigh(In.Vi8(0), In.Vi8(7)));
        hash = Hash.Add(hash, Sve2.MultiplyDoublingSaturateHigh(In.Vi8(11), In.Vi8(18)));
        Check.Result(1453, "Sve2.MultiplyDoublingSaturateHigh(Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M1454()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyDoublingSaturateHigh(In.Vi16(0), In.Vi16(7)));
        hash = Hash.Add(hash, Sve2.MultiplyDoublingSaturateHigh(In.Vi16(11), In.Vi16(18)));
        Check.Result(1454, "Sve2.MultiplyDoublingSaturateHigh(Vector<short>, Vector<short>)", hash);
    }

    private static void M1455()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyDoublingWideningAndAddSaturateEven(In.Vi32(0), In.Vi16(7), In.Vi16(14)));
        hash = Hash.Add(hash, Sve2.MultiplyDoublingWideningAndAddSaturateEven(In.Vi32(11), In.Vi16(18), In.Vi16(25)));
        Check.Result(1455, "Sve2.MultiplyDoublingWideningAndAddSaturateEven(Vector<int>, Vector<short>, Vector<short>)", hash);
    }

    private static void M1456()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyDoublingWideningAndAddSaturateEven(In.Vi64(0), In.Vi32(7), In.Vi32(14)));
        hash = Hash.Add(hash, Sve2.MultiplyDoublingWideningAndAddSaturateEven(In.Vi64(11), In.Vi32(18), In.Vi32(25)));
        Check.Result(1456, "Sve2.MultiplyDoublingWideningAndAddSaturateEven(Vector<long>, Vector<int>, Vector<int>)", hash);
    }

    private static void M1457()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyDoublingWideningAndAddSaturateEven(In.Vi16(0), In.Vi8(7), In.Vi8(14)));
        hash = Hash.Add(hash, Sve2.MultiplyDoublingWideningAndAddSaturateEven(In.Vi16(11), In.Vi8(18), In.Vi8(25)));
        Check.Result(1457, "Sve2.MultiplyDoublingWideningAndAddSaturateEven(Vector<short>, Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M1458()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyDoublingWideningAndAddSaturateEvenOdd(In.Vi32(0), In.Vi16(7), In.Vi16(14)));
        hash = Hash.Add(hash, Sve2.MultiplyDoublingWideningAndAddSaturateEvenOdd(In.Vi32(11), In.Vi16(18), In.Vi16(25)));
        Check.Result(1458, "Sve2.MultiplyDoublingWideningAndAddSaturateEvenOdd(Vector<int>, Vector<short>, Vector<short>)", hash);
    }

    private static void M1459()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyDoublingWideningAndAddSaturateEvenOdd(In.Vi64(0), In.Vi32(7), In.Vi32(14)));
        hash = Hash.Add(hash, Sve2.MultiplyDoublingWideningAndAddSaturateEvenOdd(In.Vi64(11), In.Vi32(18), In.Vi32(25)));
        Check.Result(1459, "Sve2.MultiplyDoublingWideningAndAddSaturateEvenOdd(Vector<long>, Vector<int>, Vector<int>)", hash);
    }

    private static void M1460()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyDoublingWideningAndAddSaturateEvenOdd(In.Vi16(0), In.Vi8(7), In.Vi8(14)));
        hash = Hash.Add(hash, Sve2.MultiplyDoublingWideningAndAddSaturateEvenOdd(In.Vi16(11), In.Vi8(18), In.Vi8(25)));
        Check.Result(1460, "Sve2.MultiplyDoublingWideningAndAddSaturateEvenOdd(Vector<short>, Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M1461()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyDoublingWideningAndAddSaturateOdd(In.Vi32(0), In.Vi16(7), In.Vi16(14)));
        hash = Hash.Add(hash, Sve2.MultiplyDoublingWideningAndAddSaturateOdd(In.Vi32(11), In.Vi16(18), In.Vi16(25)));
        Check.Result(1461, "Sve2.MultiplyDoublingWideningAndAddSaturateOdd(Vector<int>, Vector<short>, Vector<short>)", hash);
    }

    private static void M1462()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyDoublingWideningAndAddSaturateOdd(In.Vi64(0), In.Vi32(7), In.Vi32(14)));
        hash = Hash.Add(hash, Sve2.MultiplyDoublingWideningAndAddSaturateOdd(In.Vi64(11), In.Vi32(18), In.Vi32(25)));
        Check.Result(1462, "Sve2.MultiplyDoublingWideningAndAddSaturateOdd(Vector<long>, Vector<int>, Vector<int>)", hash);
    }

    private static void M1463()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyDoublingWideningAndAddSaturateOdd(In.Vi16(0), In.Vi8(7), In.Vi8(14)));
        hash = Hash.Add(hash, Sve2.MultiplyDoublingWideningAndAddSaturateOdd(In.Vi16(11), In.Vi8(18), In.Vi8(25)));
        Check.Result(1463, "Sve2.MultiplyDoublingWideningAndAddSaturateOdd(Vector<short>, Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M1464()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyDoublingWideningAndSubtractSaturateEven(In.Vi32(0), In.Vi16(7), In.Vi16(14)));
        hash = Hash.Add(hash, Sve2.MultiplyDoublingWideningAndSubtractSaturateEven(In.Vi32(11), In.Vi16(18), In.Vi16(25)));
        Check.Result(1464, "Sve2.MultiplyDoublingWideningAndSubtractSaturateEven(Vector<int>, Vector<short>, Vector<short>)", hash);
    }

    private static void M1465()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyDoublingWideningAndSubtractSaturateEven(In.Vi64(0), In.Vi32(7), In.Vi32(14)));
        hash = Hash.Add(hash, Sve2.MultiplyDoublingWideningAndSubtractSaturateEven(In.Vi64(11), In.Vi32(18), In.Vi32(25)));
        Check.Result(1465, "Sve2.MultiplyDoublingWideningAndSubtractSaturateEven(Vector<long>, Vector<int>, Vector<int>)", hash);
    }

    private static void M1466()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyDoublingWideningAndSubtractSaturateEven(In.Vi16(0), In.Vi8(7), In.Vi8(14)));
        hash = Hash.Add(hash, Sve2.MultiplyDoublingWideningAndSubtractSaturateEven(In.Vi16(11), In.Vi8(18), In.Vi8(25)));
        Check.Result(1466, "Sve2.MultiplyDoublingWideningAndSubtractSaturateEven(Vector<short>, Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M1467()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyDoublingWideningAndSubtractSaturateEvenOdd(In.Vi32(0), In.Vi16(7), In.Vi16(14)));
        hash = Hash.Add(hash, Sve2.MultiplyDoublingWideningAndSubtractSaturateEvenOdd(In.Vi32(11), In.Vi16(18), In.Vi16(25)));
        Check.Result(1467, "Sve2.MultiplyDoublingWideningAndSubtractSaturateEvenOdd(Vector<int>, Vector<short>, Vector<short>)", hash);
    }

    private static void M1468()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyDoublingWideningAndSubtractSaturateEvenOdd(In.Vi64(0), In.Vi32(7), In.Vi32(14)));
        hash = Hash.Add(hash, Sve2.MultiplyDoublingWideningAndSubtractSaturateEvenOdd(In.Vi64(11), In.Vi32(18), In.Vi32(25)));
        Check.Result(1468, "Sve2.MultiplyDoublingWideningAndSubtractSaturateEvenOdd(Vector<long>, Vector<int>, Vector<int>)", hash);
    }

    private static void M1469()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyDoublingWideningAndSubtractSaturateEvenOdd(In.Vi16(0), In.Vi8(7), In.Vi8(14)));
        hash = Hash.Add(hash, Sve2.MultiplyDoublingWideningAndSubtractSaturateEvenOdd(In.Vi16(11), In.Vi8(18), In.Vi8(25)));
        Check.Result(1469, "Sve2.MultiplyDoublingWideningAndSubtractSaturateEvenOdd(Vector<short>, Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M1470()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyDoublingWideningAndSubtractSaturateOdd(In.Vi32(0), In.Vi16(7), In.Vi16(14)));
        hash = Hash.Add(hash, Sve2.MultiplyDoublingWideningAndSubtractSaturateOdd(In.Vi32(11), In.Vi16(18), In.Vi16(25)));
        Check.Result(1470, "Sve2.MultiplyDoublingWideningAndSubtractSaturateOdd(Vector<int>, Vector<short>, Vector<short>)", hash);
    }

    private static void M1471()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyDoublingWideningAndSubtractSaturateOdd(In.Vi64(0), In.Vi32(7), In.Vi32(14)));
        hash = Hash.Add(hash, Sve2.MultiplyDoublingWideningAndSubtractSaturateOdd(In.Vi64(11), In.Vi32(18), In.Vi32(25)));
        Check.Result(1471, "Sve2.MultiplyDoublingWideningAndSubtractSaturateOdd(Vector<long>, Vector<int>, Vector<int>)", hash);
    }

    private static void M1472()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyDoublingWideningAndSubtractSaturateOdd(In.Vi16(0), In.Vi8(7), In.Vi8(14)));
        hash = Hash.Add(hash, Sve2.MultiplyDoublingWideningAndSubtractSaturateOdd(In.Vi16(11), In.Vi8(18), In.Vi8(25)));
        Check.Result(1472, "Sve2.MultiplyDoublingWideningAndSubtractSaturateOdd(Vector<short>, Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M1473()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyDoublingWideningBySelectedScalarAndAddSaturateEven(In.Vi32(0), In.Vi16(7), In.Vi16(14), 7));
        hash = Hash.Add(hash, Sve2.MultiplyDoublingWideningBySelectedScalarAndAddSaturateEven(In.Vi32(11), In.Vi16(18), In.Vi16(25), 1));
        Check.Result(1473, "Sve2.MultiplyDoublingWideningBySelectedScalarAndAddSaturateEven(Vector<int>, Vector<short>, Vector<short>, byte)", hash);
    }

    private static void M1474()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyDoublingWideningBySelectedScalarAndAddSaturateEven(In.Vi64(0), In.Vi32(7), In.Vi32(14), 3));
        hash = Hash.Add(hash, Sve2.MultiplyDoublingWideningBySelectedScalarAndAddSaturateEven(In.Vi64(11), In.Vi32(18), In.Vi32(25), 1));
        Check.Result(1474, "Sve2.MultiplyDoublingWideningBySelectedScalarAndAddSaturateEven(Vector<long>, Vector<int>, Vector<int>, byte)", hash);
    }

    private static void M1475()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyDoublingWideningBySelectedScalarAndAddSaturateOdd(In.Vi32(0), In.Vi16(7), In.Vi16(14), 7));
        hash = Hash.Add(hash, Sve2.MultiplyDoublingWideningBySelectedScalarAndAddSaturateOdd(In.Vi32(11), In.Vi16(18), In.Vi16(25), 1));
        Check.Result(1475, "Sve2.MultiplyDoublingWideningBySelectedScalarAndAddSaturateOdd(Vector<int>, Vector<short>, Vector<short>, byte)", hash);
    }

    private static void M1476()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyDoublingWideningBySelectedScalarAndAddSaturateOdd(In.Vi64(0), In.Vi32(7), In.Vi32(14), 3));
        hash = Hash.Add(hash, Sve2.MultiplyDoublingWideningBySelectedScalarAndAddSaturateOdd(In.Vi64(11), In.Vi32(18), In.Vi32(25), 1));
        Check.Result(1476, "Sve2.MultiplyDoublingWideningBySelectedScalarAndAddSaturateOdd(Vector<long>, Vector<int>, Vector<int>, byte)", hash);
    }

    private static void M1477()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyDoublingWideningBySelectedScalarAndSubtractSaturateEven(In.Vi32(0), In.Vi16(7), In.Vi16(14), 7));
        hash = Hash.Add(hash, Sve2.MultiplyDoublingWideningBySelectedScalarAndSubtractSaturateEven(In.Vi32(11), In.Vi16(18), In.Vi16(25), 1));
        Check.Result(1477, "Sve2.MultiplyDoublingWideningBySelectedScalarAndSubtractSaturateEven(Vector<int>, Vector<short>, Vector<short>, byte)", hash);
    }

    private static void M1478()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyDoublingWideningBySelectedScalarAndSubtractSaturateEven(In.Vi64(0), In.Vi32(7), In.Vi32(14), 3));
        hash = Hash.Add(hash, Sve2.MultiplyDoublingWideningBySelectedScalarAndSubtractSaturateEven(In.Vi64(11), In.Vi32(18), In.Vi32(25), 1));
        Check.Result(1478, "Sve2.MultiplyDoublingWideningBySelectedScalarAndSubtractSaturateEven(Vector<long>, Vector<int>, Vector<int>, byte)", hash);
    }

    private static void M1479()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyDoublingWideningBySelectedScalarAndSubtractSaturateOdd(In.Vi32(0), In.Vi16(7), In.Vi16(14), 7));
        hash = Hash.Add(hash, Sve2.MultiplyDoublingWideningBySelectedScalarAndSubtractSaturateOdd(In.Vi32(11), In.Vi16(18), In.Vi16(25), 1));
        Check.Result(1479, "Sve2.MultiplyDoublingWideningBySelectedScalarAndSubtractSaturateOdd(Vector<int>, Vector<short>, Vector<short>, byte)", hash);
    }

    private static void M1480()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyDoublingWideningBySelectedScalarAndSubtractSaturateOdd(In.Vi64(0), In.Vi32(7), In.Vi32(14), 3));
        hash = Hash.Add(hash, Sve2.MultiplyDoublingWideningBySelectedScalarAndSubtractSaturateOdd(In.Vi64(11), In.Vi32(18), In.Vi32(25), 1));
        Check.Result(1480, "Sve2.MultiplyDoublingWideningBySelectedScalarAndSubtractSaturateOdd(Vector<long>, Vector<int>, Vector<int>, byte)", hash);
    }

    private static void M1481()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyDoublingWideningSaturateEven(In.Vi32(0), In.Vi32(7)));
        hash = Hash.Add(hash, Sve2.MultiplyDoublingWideningSaturateEven(In.Vi32(11), In.Vi32(18)));
        Check.Result(1481, "Sve2.MultiplyDoublingWideningSaturateEven(Vector<int>, Vector<int>)", hash);
    }

    private static void M1482()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyDoublingWideningSaturateEven(In.Vi8(0), In.Vi8(7)));
        hash = Hash.Add(hash, Sve2.MultiplyDoublingWideningSaturateEven(In.Vi8(11), In.Vi8(18)));
        Check.Result(1482, "Sve2.MultiplyDoublingWideningSaturateEven(Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M1483()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyDoublingWideningSaturateEven(In.Vi16(0), In.Vi16(7)));
        hash = Hash.Add(hash, Sve2.MultiplyDoublingWideningSaturateEven(In.Vi16(11), In.Vi16(18)));
        Check.Result(1483, "Sve2.MultiplyDoublingWideningSaturateEven(Vector<short>, Vector<short>)", hash);
    }

    private static void M1484()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyDoublingWideningSaturateEvenBySelectedScalar(In.Vi32(0), In.Vi32(7), 3));
        hash = Hash.Add(hash, Sve2.MultiplyDoublingWideningSaturateEvenBySelectedScalar(In.Vi32(11), In.Vi32(18), 1));
        Check.Result(1484, "Sve2.MultiplyDoublingWideningSaturateEvenBySelectedScalar(Vector<int>, Vector<int>, byte)", hash);
    }

    private static void M1485()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyDoublingWideningSaturateEvenBySelectedScalar(In.Vi16(0), In.Vi16(7), 7));
        hash = Hash.Add(hash, Sve2.MultiplyDoublingWideningSaturateEvenBySelectedScalar(In.Vi16(11), In.Vi16(18), 1));
        Check.Result(1485, "Sve2.MultiplyDoublingWideningSaturateEvenBySelectedScalar(Vector<short>, Vector<short>, byte)", hash);
    }

    private static void M1486()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyDoublingWideningSaturateOdd(In.Vi32(0), In.Vi32(7)));
        hash = Hash.Add(hash, Sve2.MultiplyDoublingWideningSaturateOdd(In.Vi32(11), In.Vi32(18)));
        Check.Result(1486, "Sve2.MultiplyDoublingWideningSaturateOdd(Vector<int>, Vector<int>)", hash);
    }

    private static void M1487()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyDoublingWideningSaturateOdd(In.Vi8(0), In.Vi8(7)));
        hash = Hash.Add(hash, Sve2.MultiplyDoublingWideningSaturateOdd(In.Vi8(11), In.Vi8(18)));
        Check.Result(1487, "Sve2.MultiplyDoublingWideningSaturateOdd(Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M1488()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyDoublingWideningSaturateOdd(In.Vi16(0), In.Vi16(7)));
        hash = Hash.Add(hash, Sve2.MultiplyDoublingWideningSaturateOdd(In.Vi16(11), In.Vi16(18)));
        Check.Result(1488, "Sve2.MultiplyDoublingWideningSaturateOdd(Vector<short>, Vector<short>)", hash);
    }

    private static void M1489()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyDoublingWideningSaturateOddBySelectedScalar(In.Vi32(0), In.Vi32(7), 3));
        hash = Hash.Add(hash, Sve2.MultiplyDoublingWideningSaturateOddBySelectedScalar(In.Vi32(11), In.Vi32(18), 1));
        Check.Result(1489, "Sve2.MultiplyDoublingWideningSaturateOddBySelectedScalar(Vector<int>, Vector<int>, byte)", hash);
    }

    private static void M1490()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyDoublingWideningSaturateOddBySelectedScalar(In.Vi16(0), In.Vi16(7), 7));
        hash = Hash.Add(hash, Sve2.MultiplyDoublingWideningSaturateOddBySelectedScalar(In.Vi16(11), In.Vi16(18), 1));
        Check.Result(1490, "Sve2.MultiplyDoublingWideningSaturateOddBySelectedScalar(Vector<short>, Vector<short>, byte)", hash);
    }

    private static void M1491()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyRoundedDoublingBySelectedScalarSaturateHigh(In.Vi32(0), In.Vi32(7), 3));
        hash = Hash.Add(hash, Sve2.MultiplyRoundedDoublingBySelectedScalarSaturateHigh(In.Vi32(11), In.Vi32(18), 1));
        Check.Result(1491, "Sve2.MultiplyRoundedDoublingBySelectedScalarSaturateHigh(Vector<int>, Vector<int>, byte)", hash);
    }

    private static void M1492()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyRoundedDoublingBySelectedScalarSaturateHigh(In.Vi64(0), In.Vi64(7), 1));
        hash = Hash.Add(hash, Sve2.MultiplyRoundedDoublingBySelectedScalarSaturateHigh(In.Vi64(11), In.Vi64(18), 1));
        Check.Result(1492, "Sve2.MultiplyRoundedDoublingBySelectedScalarSaturateHigh(Vector<long>, Vector<long>, byte)", hash);
    }

    private static void M1493()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyRoundedDoublingBySelectedScalarSaturateHigh(In.Vi16(0), In.Vi16(7), 7));
        hash = Hash.Add(hash, Sve2.MultiplyRoundedDoublingBySelectedScalarSaturateHigh(In.Vi16(11), In.Vi16(18), 1));
        Check.Result(1493, "Sve2.MultiplyRoundedDoublingBySelectedScalarSaturateHigh(Vector<short>, Vector<short>, byte)", hash);
    }

    private static void M1494()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyRoundedDoublingSaturateAndAddHigh(In.Vi32(0), In.Vi32(7), In.Vi32(14)));
        hash = Hash.Add(hash, Sve2.MultiplyRoundedDoublingSaturateAndAddHigh(In.Vi32(11), In.Vi32(18), In.Vi32(25)));
        Check.Result(1494, "Sve2.MultiplyRoundedDoublingSaturateAndAddHigh(Vector<int>, Vector<int>, Vector<int>)", hash);
    }

    private static void M1495()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyRoundedDoublingSaturateAndAddHigh(In.Vi64(0), In.Vi64(7), In.Vi64(14)));
        hash = Hash.Add(hash, Sve2.MultiplyRoundedDoublingSaturateAndAddHigh(In.Vi64(11), In.Vi64(18), In.Vi64(25)));
        Check.Result(1495, "Sve2.MultiplyRoundedDoublingSaturateAndAddHigh(Vector<long>, Vector<long>, Vector<long>)", hash);
    }

    private static void M1496()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyRoundedDoublingSaturateAndAddHigh(In.Vi8(0), In.Vi8(7), In.Vi8(14)));
        hash = Hash.Add(hash, Sve2.MultiplyRoundedDoublingSaturateAndAddHigh(In.Vi8(11), In.Vi8(18), In.Vi8(25)));
        Check.Result(1496, "Sve2.MultiplyRoundedDoublingSaturateAndAddHigh(Vector<sbyte>, Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M1497()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyRoundedDoublingSaturateAndAddHigh(In.Vi16(0), In.Vi16(7), In.Vi16(14)));
        hash = Hash.Add(hash, Sve2.MultiplyRoundedDoublingSaturateAndAddHigh(In.Vi16(11), In.Vi16(18), In.Vi16(25)));
        Check.Result(1497, "Sve2.MultiplyRoundedDoublingSaturateAndAddHigh(Vector<short>, Vector<short>, Vector<short>)", hash);
    }

    private static void M1498()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyRoundedDoublingSaturateAndSubtractHigh(In.Vi32(0), In.Vi32(7), In.Vi32(14)));
        hash = Hash.Add(hash, Sve2.MultiplyRoundedDoublingSaturateAndSubtractHigh(In.Vi32(11), In.Vi32(18), In.Vi32(25)));
        Check.Result(1498, "Sve2.MultiplyRoundedDoublingSaturateAndSubtractHigh(Vector<int>, Vector<int>, Vector<int>)", hash);
    }

    private static void M1499()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyRoundedDoublingSaturateAndSubtractHigh(In.Vi64(0), In.Vi64(7), In.Vi64(14)));
        hash = Hash.Add(hash, Sve2.MultiplyRoundedDoublingSaturateAndSubtractHigh(In.Vi64(11), In.Vi64(18), In.Vi64(25)));
        Check.Result(1499, "Sve2.MultiplyRoundedDoublingSaturateAndSubtractHigh(Vector<long>, Vector<long>, Vector<long>)", hash);
    }

    private static void M1500()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyRoundedDoublingSaturateAndSubtractHigh(In.Vi8(0), In.Vi8(7), In.Vi8(14)));
        hash = Hash.Add(hash, Sve2.MultiplyRoundedDoublingSaturateAndSubtractHigh(In.Vi8(11), In.Vi8(18), In.Vi8(25)));
        Check.Result(1500, "Sve2.MultiplyRoundedDoublingSaturateAndSubtractHigh(Vector<sbyte>, Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M1501()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyRoundedDoublingSaturateAndSubtractHigh(In.Vi16(0), In.Vi16(7), In.Vi16(14)));
        hash = Hash.Add(hash, Sve2.MultiplyRoundedDoublingSaturateAndSubtractHigh(In.Vi16(11), In.Vi16(18), In.Vi16(25)));
        Check.Result(1501, "Sve2.MultiplyRoundedDoublingSaturateAndSubtractHigh(Vector<short>, Vector<short>, Vector<short>)", hash);
    }

    private static void M1502()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyRoundedDoublingSaturateBySelectedScalarAndAddHigh(In.Vi32(0), In.Vi32(7), In.Vi32(14), 3));
        hash = Hash.Add(hash, Sve2.MultiplyRoundedDoublingSaturateBySelectedScalarAndAddHigh(In.Vi32(11), In.Vi32(18), In.Vi32(25), 1));
        Check.Result(1502, "Sve2.MultiplyRoundedDoublingSaturateBySelectedScalarAndAddHigh(Vector<int>, Vector<int>, Vector<int>, byte)", hash);
    }

    private static void M1503()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyRoundedDoublingSaturateBySelectedScalarAndAddHigh(In.Vi64(0), In.Vi64(7), In.Vi64(14), 1));
        hash = Hash.Add(hash, Sve2.MultiplyRoundedDoublingSaturateBySelectedScalarAndAddHigh(In.Vi64(11), In.Vi64(18), In.Vi64(25), 1));
        Check.Result(1503, "Sve2.MultiplyRoundedDoublingSaturateBySelectedScalarAndAddHigh(Vector<long>, Vector<long>, Vector<long>, byte)", hash);
    }

    private static void M1504()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyRoundedDoublingSaturateBySelectedScalarAndAddHigh(In.Vi16(0), In.Vi16(7), In.Vi16(14), 7));
        hash = Hash.Add(hash, Sve2.MultiplyRoundedDoublingSaturateBySelectedScalarAndAddHigh(In.Vi16(11), In.Vi16(18), In.Vi16(25), 1));
        Check.Result(1504, "Sve2.MultiplyRoundedDoublingSaturateBySelectedScalarAndAddHigh(Vector<short>, Vector<short>, Vector<short>, byte)", hash);
    }

    private static void M1505()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyRoundedDoublingSaturateBySelectedScalarAndSubtractHigh(In.Vi32(0), In.Vi32(7), In.Vi32(14), 3));
        hash = Hash.Add(hash, Sve2.MultiplyRoundedDoublingSaturateBySelectedScalarAndSubtractHigh(In.Vi32(11), In.Vi32(18), In.Vi32(25), 1));
        Check.Result(1505, "Sve2.MultiplyRoundedDoublingSaturateBySelectedScalarAndSubtractHigh(Vector<int>, Vector<int>, Vector<int>, byte)", hash);
    }

    private static void M1506()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyRoundedDoublingSaturateBySelectedScalarAndSubtractHigh(In.Vi64(0), In.Vi64(7), In.Vi64(14), 1));
        hash = Hash.Add(hash, Sve2.MultiplyRoundedDoublingSaturateBySelectedScalarAndSubtractHigh(In.Vi64(11), In.Vi64(18), In.Vi64(25), 1));
        Check.Result(1506, "Sve2.MultiplyRoundedDoublingSaturateBySelectedScalarAndSubtractHigh(Vector<long>, Vector<long>, Vector<long>, byte)", hash);
    }

    private static void M1507()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyRoundedDoublingSaturateBySelectedScalarAndSubtractHigh(In.Vi16(0), In.Vi16(7), In.Vi16(14), 7));
        hash = Hash.Add(hash, Sve2.MultiplyRoundedDoublingSaturateBySelectedScalarAndSubtractHigh(In.Vi16(11), In.Vi16(18), In.Vi16(25), 1));
        Check.Result(1507, "Sve2.MultiplyRoundedDoublingSaturateBySelectedScalarAndSubtractHigh(Vector<short>, Vector<short>, Vector<short>, byte)", hash);
    }

    private static void M1508()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyRoundedDoublingSaturateHigh(In.Vi32(0), In.Vi32(7)));
        hash = Hash.Add(hash, Sve2.MultiplyRoundedDoublingSaturateHigh(In.Vi32(11), In.Vi32(18)));
        Check.Result(1508, "Sve2.MultiplyRoundedDoublingSaturateHigh(Vector<int>, Vector<int>)", hash);
    }

    private static void M1509()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyRoundedDoublingSaturateHigh(In.Vi64(0), In.Vi64(7)));
        hash = Hash.Add(hash, Sve2.MultiplyRoundedDoublingSaturateHigh(In.Vi64(11), In.Vi64(18)));
        Check.Result(1509, "Sve2.MultiplyRoundedDoublingSaturateHigh(Vector<long>, Vector<long>)", hash);
    }

    private static void M1510()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyRoundedDoublingSaturateHigh(In.Vi8(0), In.Vi8(7)));
        hash = Hash.Add(hash, Sve2.MultiplyRoundedDoublingSaturateHigh(In.Vi8(11), In.Vi8(18)));
        Check.Result(1510, "Sve2.MultiplyRoundedDoublingSaturateHigh(Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M1511()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyRoundedDoublingSaturateHigh(In.Vi16(0), In.Vi16(7)));
        hash = Hash.Add(hash, Sve2.MultiplyRoundedDoublingSaturateHigh(In.Vi16(11), In.Vi16(18)));
        Check.Result(1511, "Sve2.MultiplyRoundedDoublingSaturateHigh(Vector<short>, Vector<short>)", hash);
    }

    private static void M1512()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplySubtractBySelectedScalar(In.Vi32(0), In.Vi32(7), In.Vi32(14), 3));
        hash = Hash.Add(hash, Sve2.MultiplySubtractBySelectedScalar(In.Vi32(11), In.Vi32(18), In.Vi32(25), 1));
        Check.Result(1512, "Sve2.MultiplySubtractBySelectedScalar(Vector<int>, Vector<int>, Vector<int>, byte)", hash);
    }

    private static void M1513()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplySubtractBySelectedScalar(In.Vi64(0), In.Vi64(7), In.Vi64(14), 1));
        hash = Hash.Add(hash, Sve2.MultiplySubtractBySelectedScalar(In.Vi64(11), In.Vi64(18), In.Vi64(25), 1));
        Check.Result(1513, "Sve2.MultiplySubtractBySelectedScalar(Vector<long>, Vector<long>, Vector<long>, byte)", hash);
    }

    private static void M1514()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplySubtractBySelectedScalar(In.Vi16(0), In.Vi16(7), In.Vi16(14), 7));
        hash = Hash.Add(hash, Sve2.MultiplySubtractBySelectedScalar(In.Vi16(11), In.Vi16(18), In.Vi16(25), 1));
        Check.Result(1514, "Sve2.MultiplySubtractBySelectedScalar(Vector<short>, Vector<short>, Vector<short>, byte)", hash);
    }

    private static void M1515()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplySubtractBySelectedScalar(In.Vu32(0), In.Vu32(7), In.Vu32(14), 3));
        hash = Hash.Add(hash, Sve2.MultiplySubtractBySelectedScalar(In.Vu32(11), In.Vu32(18), In.Vu32(25), 1));
        Check.Result(1515, "Sve2.MultiplySubtractBySelectedScalar(Vector<uint>, Vector<uint>, Vector<uint>, byte)", hash);
    }

    private static void M1516()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplySubtractBySelectedScalar(In.Vu64(0), In.Vu64(7), In.Vu64(14), 1));
        hash = Hash.Add(hash, Sve2.MultiplySubtractBySelectedScalar(In.Vu64(11), In.Vu64(18), In.Vu64(25), 1));
        Check.Result(1516, "Sve2.MultiplySubtractBySelectedScalar(Vector<ulong>, Vector<ulong>, Vector<ulong>, byte)", hash);
    }

    private static void M1517()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplySubtractBySelectedScalar(In.Vu16(0), In.Vu16(7), In.Vu16(14), 7));
        hash = Hash.Add(hash, Sve2.MultiplySubtractBySelectedScalar(In.Vu16(11), In.Vu16(18), In.Vu16(25), 1));
        Check.Result(1517, "Sve2.MultiplySubtractBySelectedScalar(Vector<ushort>, Vector<ushort>, Vector<ushort>, byte)", hash);
    }

    private static void M1518()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyWideningEven(In.Vu8(0), In.Vu8(7)));
        hash = Hash.Add(hash, Sve2.MultiplyWideningEven(In.Vu8(11), In.Vu8(18)));
        Check.Result(1518, "Sve2.MultiplyWideningEven(Vector<byte>, Vector<byte>)", hash);
    }

    private static void M1519()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyWideningEven(In.Vi32(0), In.Vi32(7)));
        hash = Hash.Add(hash, Sve2.MultiplyWideningEven(In.Vi32(11), In.Vi32(18)));
        Check.Result(1519, "Sve2.MultiplyWideningEven(Vector<int>, Vector<int>)", hash);
    }

    private static void M1520()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyWideningEven(In.Vi8(0), In.Vi8(7)));
        hash = Hash.Add(hash, Sve2.MultiplyWideningEven(In.Vi8(11), In.Vi8(18)));
        Check.Result(1520, "Sve2.MultiplyWideningEven(Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M1521()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyWideningEven(In.Vi16(0), In.Vi16(7)));
        hash = Hash.Add(hash, Sve2.MultiplyWideningEven(In.Vi16(11), In.Vi16(18)));
        Check.Result(1521, "Sve2.MultiplyWideningEven(Vector<short>, Vector<short>)", hash);
    }

    private static void M1522()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyWideningEven(In.Vu32(0), In.Vu32(7)));
        hash = Hash.Add(hash, Sve2.MultiplyWideningEven(In.Vu32(11), In.Vu32(18)));
        Check.Result(1522, "Sve2.MultiplyWideningEven(Vector<uint>, Vector<uint>)", hash);
    }

    private static void M1523()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyWideningEven(In.Vu16(0), In.Vu16(7)));
        hash = Hash.Add(hash, Sve2.MultiplyWideningEven(In.Vu16(11), In.Vu16(18)));
        Check.Result(1523, "Sve2.MultiplyWideningEven(Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M1524()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyWideningEvenAndAdd(In.Vi32(0), In.Vi16(7), In.Vi16(14)));
        hash = Hash.Add(hash, Sve2.MultiplyWideningEvenAndAdd(In.Vi32(11), In.Vi16(18), In.Vi16(25)));
        Check.Result(1524, "Sve2.MultiplyWideningEvenAndAdd(Vector<int>, Vector<short>, Vector<short>)", hash);
    }

    private static void M1525()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyWideningEvenAndAdd(In.Vi64(0), In.Vi32(7), In.Vi32(14)));
        hash = Hash.Add(hash, Sve2.MultiplyWideningEvenAndAdd(In.Vi64(11), In.Vi32(18), In.Vi32(25)));
        Check.Result(1525, "Sve2.MultiplyWideningEvenAndAdd(Vector<long>, Vector<int>, Vector<int>)", hash);
    }

    private static void M1526()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyWideningEvenAndAdd(In.Vi16(0), In.Vi8(7), In.Vi8(14)));
        hash = Hash.Add(hash, Sve2.MultiplyWideningEvenAndAdd(In.Vi16(11), In.Vi8(18), In.Vi8(25)));
        Check.Result(1526, "Sve2.MultiplyWideningEvenAndAdd(Vector<short>, Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M1527()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyWideningEvenAndAdd(In.Vu32(0), In.Vu16(7), In.Vu16(14)));
        hash = Hash.Add(hash, Sve2.MultiplyWideningEvenAndAdd(In.Vu32(11), In.Vu16(18), In.Vu16(25)));
        Check.Result(1527, "Sve2.MultiplyWideningEvenAndAdd(Vector<uint>, Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M1528()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyWideningEvenAndAdd(In.Vu64(0), In.Vu32(7), In.Vu32(14)));
        hash = Hash.Add(hash, Sve2.MultiplyWideningEvenAndAdd(In.Vu64(11), In.Vu32(18), In.Vu32(25)));
        Check.Result(1528, "Sve2.MultiplyWideningEvenAndAdd(Vector<ulong>, Vector<uint>, Vector<uint>)", hash);
    }

    private static void M1529()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyWideningEvenAndAdd(In.Vu16(0), In.Vu8(7), In.Vu8(14)));
        hash = Hash.Add(hash, Sve2.MultiplyWideningEvenAndAdd(In.Vu16(11), In.Vu8(18), In.Vu8(25)));
        Check.Result(1529, "Sve2.MultiplyWideningEvenAndAdd(Vector<ushort>, Vector<byte>, Vector<byte>)", hash);
    }

    private static void M1530()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyWideningEvenAndSubtract(In.Vi32(0), In.Vi16(7), In.Vi16(14)));
        hash = Hash.Add(hash, Sve2.MultiplyWideningEvenAndSubtract(In.Vi32(11), In.Vi16(18), In.Vi16(25)));
        Check.Result(1530, "Sve2.MultiplyWideningEvenAndSubtract(Vector<int>, Vector<short>, Vector<short>)", hash);
    }

    private static void M1531()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyWideningEvenAndSubtract(In.Vi64(0), In.Vi32(7), In.Vi32(14)));
        hash = Hash.Add(hash, Sve2.MultiplyWideningEvenAndSubtract(In.Vi64(11), In.Vi32(18), In.Vi32(25)));
        Check.Result(1531, "Sve2.MultiplyWideningEvenAndSubtract(Vector<long>, Vector<int>, Vector<int>)", hash);
    }

    private static void M1532()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyWideningEvenAndSubtract(In.Vi16(0), In.Vi8(7), In.Vi8(14)));
        hash = Hash.Add(hash, Sve2.MultiplyWideningEvenAndSubtract(In.Vi16(11), In.Vi8(18), In.Vi8(25)));
        Check.Result(1532, "Sve2.MultiplyWideningEvenAndSubtract(Vector<short>, Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M1533()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyWideningEvenAndSubtract(In.Vu32(0), In.Vu16(7), In.Vu16(14)));
        hash = Hash.Add(hash, Sve2.MultiplyWideningEvenAndSubtract(In.Vu32(11), In.Vu16(18), In.Vu16(25)));
        Check.Result(1533, "Sve2.MultiplyWideningEvenAndSubtract(Vector<uint>, Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M1534()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyWideningEvenAndSubtract(In.Vu64(0), In.Vu32(7), In.Vu32(14)));
        hash = Hash.Add(hash, Sve2.MultiplyWideningEvenAndSubtract(In.Vu64(11), In.Vu32(18), In.Vu32(25)));
        Check.Result(1534, "Sve2.MultiplyWideningEvenAndSubtract(Vector<ulong>, Vector<uint>, Vector<uint>)", hash);
    }

    private static void M1535()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyWideningEvenAndSubtract(In.Vu16(0), In.Vu8(7), In.Vu8(14)));
        hash = Hash.Add(hash, Sve2.MultiplyWideningEvenAndSubtract(In.Vu16(11), In.Vu8(18), In.Vu8(25)));
        Check.Result(1535, "Sve2.MultiplyWideningEvenAndSubtract(Vector<ushort>, Vector<byte>, Vector<byte>)", hash);
    }

    private static void M1536()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyWideningOdd(In.Vu8(0), In.Vu8(7)));
        hash = Hash.Add(hash, Sve2.MultiplyWideningOdd(In.Vu8(11), In.Vu8(18)));
        Check.Result(1536, "Sve2.MultiplyWideningOdd(Vector<byte>, Vector<byte>)", hash);
    }

    private static void M1537()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyWideningOdd(In.Vi32(0), In.Vi32(7)));
        hash = Hash.Add(hash, Sve2.MultiplyWideningOdd(In.Vi32(11), In.Vi32(18)));
        Check.Result(1537, "Sve2.MultiplyWideningOdd(Vector<int>, Vector<int>)", hash);
    }

    private static void M1538()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyWideningOdd(In.Vi8(0), In.Vi8(7)));
        hash = Hash.Add(hash, Sve2.MultiplyWideningOdd(In.Vi8(11), In.Vi8(18)));
        Check.Result(1538, "Sve2.MultiplyWideningOdd(Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M1539()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyWideningOdd(In.Vi16(0), In.Vi16(7)));
        hash = Hash.Add(hash, Sve2.MultiplyWideningOdd(In.Vi16(11), In.Vi16(18)));
        Check.Result(1539, "Sve2.MultiplyWideningOdd(Vector<short>, Vector<short>)", hash);
    }

    private static void M1540()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyWideningOdd(In.Vu32(0), In.Vu32(7)));
        hash = Hash.Add(hash, Sve2.MultiplyWideningOdd(In.Vu32(11), In.Vu32(18)));
        Check.Result(1540, "Sve2.MultiplyWideningOdd(Vector<uint>, Vector<uint>)", hash);
    }

    private static void M1541()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyWideningOdd(In.Vu16(0), In.Vu16(7)));
        hash = Hash.Add(hash, Sve2.MultiplyWideningOdd(In.Vu16(11), In.Vu16(18)));
        Check.Result(1541, "Sve2.MultiplyWideningOdd(Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M1542()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyWideningOddAndAdd(In.Vi32(0), In.Vi16(7), In.Vi16(14)));
        hash = Hash.Add(hash, Sve2.MultiplyWideningOddAndAdd(In.Vi32(11), In.Vi16(18), In.Vi16(25)));
        Check.Result(1542, "Sve2.MultiplyWideningOddAndAdd(Vector<int>, Vector<short>, Vector<short>)", hash);
    }

    private static void M1543()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyWideningOddAndAdd(In.Vi64(0), In.Vi32(7), In.Vi32(14)));
        hash = Hash.Add(hash, Sve2.MultiplyWideningOddAndAdd(In.Vi64(11), In.Vi32(18), In.Vi32(25)));
        Check.Result(1543, "Sve2.MultiplyWideningOddAndAdd(Vector<long>, Vector<int>, Vector<int>)", hash);
    }

    private static void M1544()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyWideningOddAndAdd(In.Vi16(0), In.Vi8(7), In.Vi8(14)));
        hash = Hash.Add(hash, Sve2.MultiplyWideningOddAndAdd(In.Vi16(11), In.Vi8(18), In.Vi8(25)));
        Check.Result(1544, "Sve2.MultiplyWideningOddAndAdd(Vector<short>, Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M1545()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyWideningOddAndAdd(In.Vu32(0), In.Vu16(7), In.Vu16(14)));
        hash = Hash.Add(hash, Sve2.MultiplyWideningOddAndAdd(In.Vu32(11), In.Vu16(18), In.Vu16(25)));
        Check.Result(1545, "Sve2.MultiplyWideningOddAndAdd(Vector<uint>, Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M1546()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyWideningOddAndAdd(In.Vu64(0), In.Vu32(7), In.Vu32(14)));
        hash = Hash.Add(hash, Sve2.MultiplyWideningOddAndAdd(In.Vu64(11), In.Vu32(18), In.Vu32(25)));
        Check.Result(1546, "Sve2.MultiplyWideningOddAndAdd(Vector<ulong>, Vector<uint>, Vector<uint>)", hash);
    }

    private static void M1547()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyWideningOddAndAdd(In.Vu16(0), In.Vu8(7), In.Vu8(14)));
        hash = Hash.Add(hash, Sve2.MultiplyWideningOddAndAdd(In.Vu16(11), In.Vu8(18), In.Vu8(25)));
        Check.Result(1547, "Sve2.MultiplyWideningOddAndAdd(Vector<ushort>, Vector<byte>, Vector<byte>)", hash);
    }

    private static void M1548()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyWideningOddAndSubtract(In.Vi32(0), In.Vi16(7), In.Vi16(14)));
        hash = Hash.Add(hash, Sve2.MultiplyWideningOddAndSubtract(In.Vi32(11), In.Vi16(18), In.Vi16(25)));
        Check.Result(1548, "Sve2.MultiplyWideningOddAndSubtract(Vector<int>, Vector<short>, Vector<short>)", hash);
    }

    private static void M1549()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyWideningOddAndSubtract(In.Vi64(0), In.Vi32(7), In.Vi32(14)));
        hash = Hash.Add(hash, Sve2.MultiplyWideningOddAndSubtract(In.Vi64(11), In.Vi32(18), In.Vi32(25)));
        Check.Result(1549, "Sve2.MultiplyWideningOddAndSubtract(Vector<long>, Vector<int>, Vector<int>)", hash);
    }

    private static void M1550()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyWideningOddAndSubtract(In.Vi16(0), In.Vi8(7), In.Vi8(14)));
        hash = Hash.Add(hash, Sve2.MultiplyWideningOddAndSubtract(In.Vi16(11), In.Vi8(18), In.Vi8(25)));
        Check.Result(1550, "Sve2.MultiplyWideningOddAndSubtract(Vector<short>, Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M1551()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyWideningOddAndSubtract(In.Vu32(0), In.Vu16(7), In.Vu16(14)));
        hash = Hash.Add(hash, Sve2.MultiplyWideningOddAndSubtract(In.Vu32(11), In.Vu16(18), In.Vu16(25)));
        Check.Result(1551, "Sve2.MultiplyWideningOddAndSubtract(Vector<uint>, Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M1552()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyWideningOddAndSubtract(In.Vu64(0), In.Vu32(7), In.Vu32(14)));
        hash = Hash.Add(hash, Sve2.MultiplyWideningOddAndSubtract(In.Vu64(11), In.Vu32(18), In.Vu32(25)));
        Check.Result(1552, "Sve2.MultiplyWideningOddAndSubtract(Vector<ulong>, Vector<uint>, Vector<uint>)", hash);
    }

    private static void M1553()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.MultiplyWideningOddAndSubtract(In.Vu16(0), In.Vu8(7), In.Vu8(14)));
        hash = Hash.Add(hash, Sve2.MultiplyWideningOddAndSubtract(In.Vu16(11), In.Vu8(18), In.Vu8(25)));
        Check.Result(1553, "Sve2.MultiplyWideningOddAndSubtract(Vector<ushort>, Vector<byte>, Vector<byte>)", hash);
    }

    private static void M1554()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.NegateSaturate(In.Vi32(0)));
        hash = Hash.Add(hash, Sve2.NegateSaturate(In.Vi32(11)));
        Check.Result(1554, "Sve2.NegateSaturate(Vector<int>)", hash);
    }

    private static void M1555()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.NegateSaturate(In.Vi64(0)));
        hash = Hash.Add(hash, Sve2.NegateSaturate(In.Vi64(11)));
        Check.Result(1555, "Sve2.NegateSaturate(Vector<long>)", hash);
    }

    private static void M1556()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.NegateSaturate(In.Vi8(0)));
        hash = Hash.Add(hash, Sve2.NegateSaturate(In.Vi8(11)));
        Check.Result(1556, "Sve2.NegateSaturate(Vector<sbyte>)", hash);
    }

    private static void M1557()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.NegateSaturate(In.Vi16(0)));
        hash = Hash.Add(hash, Sve2.NegateSaturate(In.Vi16(11)));
        Check.Result(1557, "Sve2.NegateSaturate(Vector<short>)", hash);
    }

    private static void M1558()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.NoMatch(In.Masku8(0), In.Vu8(7), In.Vu8(14)));
        hash = Hash.Add(hash, Sve2.NoMatch(In.Masku8(16), In.Vu8(18), In.Vu8(25)));
        Check.Result(1558, "Sve2.NoMatch(Vector<byte>, Vector<byte>, Vector<byte>)", hash);
    }

    private static void M1559()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.NoMatch(In.Maski8(0), In.Vi8(7), In.Vi8(14)));
        hash = Hash.Add(hash, Sve2.NoMatch(In.Maski8(16), In.Vi8(18), In.Vi8(25)));
        Check.Result(1559, "Sve2.NoMatch(Vector<sbyte>, Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M1560()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.NoMatch(In.Maski16(0), In.Vi16(7), In.Vi16(14)));
        hash = Hash.Add(hash, Sve2.NoMatch(In.Maski16(16), In.Vi16(18), In.Vi16(25)));
        Check.Result(1560, "Sve2.NoMatch(Vector<short>, Vector<short>, Vector<short>)", hash);
    }

    private static void M1561()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.NoMatch(In.Masku16(0), In.Vu16(7), In.Vu16(14)));
        hash = Hash.Add(hash, Sve2.NoMatch(In.Masku16(16), In.Vu16(18), In.Vu16(25)));
        Check.Result(1561, "Sve2.NoMatch(Vector<ushort>, Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M1562()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.PolynomialMultiply(In.Vu8(0), In.Vu8(7)));
        hash = Hash.Add(hash, Sve2.PolynomialMultiply(In.Vu8(11), In.Vu8(18)));
        Check.Result(1562, "Sve2.PolynomialMultiply(Vector<byte>, Vector<byte>)", hash);
    }

    private static void M1563()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.PolynomialMultiply(In.Vi8(0), In.Vi8(7)));
        hash = Hash.Add(hash, Sve2.PolynomialMultiply(In.Vi8(11), In.Vi8(18)));
        Check.Result(1563, "Sve2.PolynomialMultiply(Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M1564()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.PolynomialMultiplyWideningEven(In.Vu8(0), In.Vu8(7)));
        hash = Hash.Add(hash, Sve2.PolynomialMultiplyWideningEven(In.Vu8(11), In.Vu8(18)));
        Check.Result(1564, "Sve2.PolynomialMultiplyWideningEven(Vector<byte>, Vector<byte>)", hash);
    }

    private static void M1565()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.PolynomialMultiplyWideningEven(In.Vu32(0), In.Vu32(7)));
        hash = Hash.Add(hash, Sve2.PolynomialMultiplyWideningEven(In.Vu32(11), In.Vu32(18)));
        Check.Result(1565, "Sve2.PolynomialMultiplyWideningEven(Vector<uint>, Vector<uint>)", hash);
    }

    private static void M1566()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.PolynomialMultiplyWideningOdd(In.Vu8(0), In.Vu8(7)));
        hash = Hash.Add(hash, Sve2.PolynomialMultiplyWideningOdd(In.Vu8(11), In.Vu8(18)));
        Check.Result(1566, "Sve2.PolynomialMultiplyWideningOdd(Vector<byte>, Vector<byte>)", hash);
    }

    private static void M1567()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.PolynomialMultiplyWideningOdd(In.Vu32(0), In.Vu32(7)));
        hash = Hash.Add(hash, Sve2.PolynomialMultiplyWideningOdd(In.Vu32(11), In.Vu32(18)));
        Check.Result(1567, "Sve2.PolynomialMultiplyWideningOdd(Vector<uint>, Vector<uint>)", hash);
    }

    private static void M1568()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ReciprocalEstimate(In.Vu32(0)));
        hash = Hash.Add(hash, Sve2.ReciprocalEstimate(In.Vu32(11)));
        Check.Result(1568, "Sve2.ReciprocalEstimate(Vector<uint>)", hash);
    }

    private static void M1569()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ReciprocalSqrtEstimate(In.Vu32(0)));
        hash = Hash.Add(hash, Sve2.ReciprocalSqrtEstimate(In.Vu32(11)));
        Check.Result(1569, "Sve2.ReciprocalSqrtEstimate(Vector<uint>)", hash);
    }

    private static void M1570()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SaturatingExtractNarrowingLower(In.Vi32(0)));
        hash = Hash.Add(hash, Sve2.SaturatingExtractNarrowingLower(In.Vi32(11)));
        Check.Result(1570, "Sve2.SaturatingExtractNarrowingLower(Vector<int>)", hash);
    }

    private static void M1571()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SaturatingExtractNarrowingLower(In.Vi64(0)));
        hash = Hash.Add(hash, Sve2.SaturatingExtractNarrowingLower(In.Vi64(11)));
        Check.Result(1571, "Sve2.SaturatingExtractNarrowingLower(Vector<long>)", hash);
    }

    private static void M1572()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SaturatingExtractNarrowingLower(In.Vi16(0)));
        hash = Hash.Add(hash, Sve2.SaturatingExtractNarrowingLower(In.Vi16(11)));
        Check.Result(1572, "Sve2.SaturatingExtractNarrowingLower(Vector<short>)", hash);
    }

    private static void M1573()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SaturatingExtractNarrowingLower(In.Vu32(0)));
        hash = Hash.Add(hash, Sve2.SaturatingExtractNarrowingLower(In.Vu32(11)));
        Check.Result(1573, "Sve2.SaturatingExtractNarrowingLower(Vector<uint>)", hash);
    }

    private static void M1574()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SaturatingExtractNarrowingLower(In.Vu64(0)));
        hash = Hash.Add(hash, Sve2.SaturatingExtractNarrowingLower(In.Vu64(11)));
        Check.Result(1574, "Sve2.SaturatingExtractNarrowingLower(Vector<ulong>)", hash);
    }

    private static void M1575()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SaturatingExtractNarrowingLower(In.Vu16(0)));
        hash = Hash.Add(hash, Sve2.SaturatingExtractNarrowingLower(In.Vu16(11)));
        Check.Result(1575, "Sve2.SaturatingExtractNarrowingLower(Vector<ushort>)", hash);
    }

    private static void M1576()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SaturatingExtractNarrowingUpper(In.Vu8(0), In.Vu16(7)));
        hash = Hash.Add(hash, Sve2.SaturatingExtractNarrowingUpper(In.Vu8(11), In.Vu16(18)));
        Check.Result(1576, "Sve2.SaturatingExtractNarrowingUpper(Vector<byte>, Vector<ushort>)", hash);
    }

    private static void M1577()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SaturatingExtractNarrowingUpper(In.Vi32(0), In.Vi64(7)));
        hash = Hash.Add(hash, Sve2.SaturatingExtractNarrowingUpper(In.Vi32(11), In.Vi64(18)));
        Check.Result(1577, "Sve2.SaturatingExtractNarrowingUpper(Vector<int>, Vector<long>)", hash);
    }

    private static void M1578()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SaturatingExtractNarrowingUpper(In.Vi8(0), In.Vi16(7)));
        hash = Hash.Add(hash, Sve2.SaturatingExtractNarrowingUpper(In.Vi8(11), In.Vi16(18)));
        Check.Result(1578, "Sve2.SaturatingExtractNarrowingUpper(Vector<sbyte>, Vector<short>)", hash);
    }

    private static void M1579()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SaturatingExtractNarrowingUpper(In.Vi16(0), In.Vi32(7)));
        hash = Hash.Add(hash, Sve2.SaturatingExtractNarrowingUpper(In.Vi16(11), In.Vi32(18)));
        Check.Result(1579, "Sve2.SaturatingExtractNarrowingUpper(Vector<short>, Vector<int>)", hash);
    }

    private static void M1580()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SaturatingExtractNarrowingUpper(In.Vu32(0), In.Vu64(7)));
        hash = Hash.Add(hash, Sve2.SaturatingExtractNarrowingUpper(In.Vu32(11), In.Vu64(18)));
        Check.Result(1580, "Sve2.SaturatingExtractNarrowingUpper(Vector<uint>, Vector<ulong>)", hash);
    }

    private static void M1581()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SaturatingExtractNarrowingUpper(In.Vu16(0), In.Vu32(7)));
        hash = Hash.Add(hash, Sve2.SaturatingExtractNarrowingUpper(In.Vu16(11), In.Vu32(18)));
        Check.Result(1581, "Sve2.SaturatingExtractNarrowingUpper(Vector<ushort>, Vector<uint>)", hash);
    }

    private static void M1582()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SaturatingExtractUnsignedNarrowingLower(In.Vi32(0)));
        hash = Hash.Add(hash, Sve2.SaturatingExtractUnsignedNarrowingLower(In.Vi32(11)));
        Check.Result(1582, "Sve2.SaturatingExtractUnsignedNarrowingLower(Vector<int>)", hash);
    }

    private static void M1583()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SaturatingExtractUnsignedNarrowingLower(In.Vi64(0)));
        hash = Hash.Add(hash, Sve2.SaturatingExtractUnsignedNarrowingLower(In.Vi64(11)));
        Check.Result(1583, "Sve2.SaturatingExtractUnsignedNarrowingLower(Vector<long>)", hash);
    }

    private static void M1584()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SaturatingExtractUnsignedNarrowingLower(In.Vi16(0)));
        hash = Hash.Add(hash, Sve2.SaturatingExtractUnsignedNarrowingLower(In.Vi16(11)));
        Check.Result(1584, "Sve2.SaturatingExtractUnsignedNarrowingLower(Vector<short>)", hash);
    }

    private static void M1585()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SaturatingExtractUnsignedNarrowingUpper(In.Vu8(0), In.Vi16(7)));
        hash = Hash.Add(hash, Sve2.SaturatingExtractUnsignedNarrowingUpper(In.Vu8(11), In.Vi16(18)));
        Check.Result(1585, "Sve2.SaturatingExtractUnsignedNarrowingUpper(Vector<byte>, Vector<short>)", hash);
    }

    private static void M1586()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SaturatingExtractUnsignedNarrowingUpper(In.Vu32(0), In.Vi64(7)));
        hash = Hash.Add(hash, Sve2.SaturatingExtractUnsignedNarrowingUpper(In.Vu32(11), In.Vi64(18)));
        Check.Result(1586, "Sve2.SaturatingExtractUnsignedNarrowingUpper(Vector<uint>, Vector<long>)", hash);
    }

    private static void M1587()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SaturatingExtractUnsignedNarrowingUpper(In.Vu16(0), In.Vi32(7)));
        hash = Hash.Add(hash, Sve2.SaturatingExtractUnsignedNarrowingUpper(In.Vu16(11), In.Vi32(18)));
        Check.Result(1587, "Sve2.SaturatingExtractUnsignedNarrowingUpper(Vector<ushort>, Vector<int>)", hash);
    }

    private static void M1588()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftArithmeticRounded(In.Vi32(0), In.Counti32(1)));
        hash = Hash.Add(hash, Sve2.ShiftArithmeticRounded(In.Vi32(11), In.Counti32(17)));
        Check.Result(1588, "Sve2.ShiftArithmeticRounded(Vector<int>, Vector<int>)", hash);
    }

    private static void M1589()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftArithmeticRounded(In.Vi64(0), In.Counti64(1)));
        hash = Hash.Add(hash, Sve2.ShiftArithmeticRounded(In.Vi64(11), In.Counti64(17)));
        Check.Result(1589, "Sve2.ShiftArithmeticRounded(Vector<long>, Vector<long>)", hash);
    }

    private static void M1590()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftArithmeticRounded(In.Vi8(0), In.Counti8(1)));
        hash = Hash.Add(hash, Sve2.ShiftArithmeticRounded(In.Vi8(11), In.Counti8(17)));
        Check.Result(1590, "Sve2.ShiftArithmeticRounded(Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M1591()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftArithmeticRounded(In.Vi16(0), In.Counti16(1)));
        hash = Hash.Add(hash, Sve2.ShiftArithmeticRounded(In.Vi16(11), In.Counti16(17)));
        Check.Result(1591, "Sve2.ShiftArithmeticRounded(Vector<short>, Vector<short>)", hash);
    }

    private static void M1592()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftArithmeticRoundedSaturate(In.Vi32(0), In.Counti32(1)));
        hash = Hash.Add(hash, Sve2.ShiftArithmeticRoundedSaturate(In.Vi32(11), In.Counti32(17)));
        Check.Result(1592, "Sve2.ShiftArithmeticRoundedSaturate(Vector<int>, Vector<int>)", hash);
    }

    private static void M1593()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftArithmeticRoundedSaturate(In.Vi64(0), In.Counti64(1)));
        hash = Hash.Add(hash, Sve2.ShiftArithmeticRoundedSaturate(In.Vi64(11), In.Counti64(17)));
        Check.Result(1593, "Sve2.ShiftArithmeticRoundedSaturate(Vector<long>, Vector<long>)", hash);
    }

    private static void M1594()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftArithmeticRoundedSaturate(In.Vi8(0), In.Counti8(1)));
        hash = Hash.Add(hash, Sve2.ShiftArithmeticRoundedSaturate(In.Vi8(11), In.Counti8(17)));
        Check.Result(1594, "Sve2.ShiftArithmeticRoundedSaturate(Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M1595()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftArithmeticRoundedSaturate(In.Vi16(0), In.Counti16(1)));
        hash = Hash.Add(hash, Sve2.ShiftArithmeticRoundedSaturate(In.Vi16(11), In.Counti16(17)));
        Check.Result(1595, "Sve2.ShiftArithmeticRoundedSaturate(Vector<short>, Vector<short>)", hash);
    }

    private static void M1596()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftArithmeticSaturate(In.Vi32(0), In.Counti32(1)));
        hash = Hash.Add(hash, Sve2.ShiftArithmeticSaturate(In.Vi32(11), In.Counti32(17)));
        Check.Result(1596, "Sve2.ShiftArithmeticSaturate(Vector<int>, Vector<int>)", hash);
    }

    private static void M1597()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftArithmeticSaturate(In.Vi64(0), In.Counti64(1)));
        hash = Hash.Add(hash, Sve2.ShiftArithmeticSaturate(In.Vi64(11), In.Counti64(17)));
        Check.Result(1597, "Sve2.ShiftArithmeticSaturate(Vector<long>, Vector<long>)", hash);
    }

    private static void M1598()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftArithmeticSaturate(In.Vi8(0), In.Counti8(1)));
        hash = Hash.Add(hash, Sve2.ShiftArithmeticSaturate(In.Vi8(11), In.Counti8(17)));
        Check.Result(1598, "Sve2.ShiftArithmeticSaturate(Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M1599()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftArithmeticSaturate(In.Vi16(0), In.Counti16(1)));
        hash = Hash.Add(hash, Sve2.ShiftArithmeticSaturate(In.Vi16(11), In.Counti16(17)));
        Check.Result(1599, "Sve2.ShiftArithmeticSaturate(Vector<short>, Vector<short>)", hash);
    }

    private static void M1600()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftLeftAndInsert(In.Vu8(0), In.Vu8(7), 7));
        hash = Hash.Add(hash, Sve2.ShiftLeftAndInsert(In.Vu8(11), In.Vu8(18), 1));
        Check.Result(1600, "Sve2.ShiftLeftAndInsert(Vector<byte>, Vector<byte>, byte)", hash);
    }

    private static void M1601()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftLeftAndInsert(In.Vi32(0), In.Vi32(7), 22));
        hash = Hash.Add(hash, Sve2.ShiftLeftAndInsert(In.Vi32(11), In.Vi32(18), 1));
        Check.Result(1601, "Sve2.ShiftLeftAndInsert(Vector<int>, Vector<int>, byte)", hash);
    }

    private static void M1602()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftLeftAndInsert(In.Vi64(0), In.Vi64(7), 45));
        hash = Hash.Add(hash, Sve2.ShiftLeftAndInsert(In.Vi64(11), In.Vi64(18), 1));
        Check.Result(1602, "Sve2.ShiftLeftAndInsert(Vector<long>, Vector<long>, byte)", hash);
    }

    private static void M1603()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftLeftAndInsert(In.Vi8(0), In.Vi8(7), 7));
        hash = Hash.Add(hash, Sve2.ShiftLeftAndInsert(In.Vi8(11), In.Vi8(18), 1));
        Check.Result(1603, "Sve2.ShiftLeftAndInsert(Vector<sbyte>, Vector<sbyte>, byte)", hash);
    }

    private static void M1604()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftLeftAndInsert(In.Vi16(0), In.Vi16(7), 10));
        hash = Hash.Add(hash, Sve2.ShiftLeftAndInsert(In.Vi16(11), In.Vi16(18), 1));
        Check.Result(1604, "Sve2.ShiftLeftAndInsert(Vector<short>, Vector<short>, byte)", hash);
    }

    private static void M1605()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftLeftAndInsert(In.Vu32(0), In.Vu32(7), 22));
        hash = Hash.Add(hash, Sve2.ShiftLeftAndInsert(In.Vu32(11), In.Vu32(18), 1));
        Check.Result(1605, "Sve2.ShiftLeftAndInsert(Vector<uint>, Vector<uint>, byte)", hash);
    }

    private static void M1606()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftLeftAndInsert(In.Vu64(0), In.Vu64(7), 45));
        hash = Hash.Add(hash, Sve2.ShiftLeftAndInsert(In.Vu64(11), In.Vu64(18), 1));
        Check.Result(1606, "Sve2.ShiftLeftAndInsert(Vector<ulong>, Vector<ulong>, byte)", hash);
    }

    private static void M1607()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftLeftAndInsert(In.Vu16(0), In.Vu16(7), 10));
        hash = Hash.Add(hash, Sve2.ShiftLeftAndInsert(In.Vu16(11), In.Vu16(18), 1));
        Check.Result(1607, "Sve2.ShiftLeftAndInsert(Vector<ushort>, Vector<ushort>, byte)", hash);
    }

    private static void M1608()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftLeftLogicalSaturate(In.Vu8(0), In.Counti8(1)));
        hash = Hash.Add(hash, Sve2.ShiftLeftLogicalSaturate(In.Vu8(11), In.Counti8(17)));
        Check.Result(1608, "Sve2.ShiftLeftLogicalSaturate(Vector<byte>, Vector<sbyte>)", hash);
    }

    private static void M1609()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftLeftLogicalSaturate(In.Vu32(0), In.Counti32(1)));
        hash = Hash.Add(hash, Sve2.ShiftLeftLogicalSaturate(In.Vu32(11), In.Counti32(17)));
        Check.Result(1609, "Sve2.ShiftLeftLogicalSaturate(Vector<uint>, Vector<int>)", hash);
    }

    private static void M1610()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftLeftLogicalSaturate(In.Vu64(0), In.Counti64(1)));
        hash = Hash.Add(hash, Sve2.ShiftLeftLogicalSaturate(In.Vu64(11), In.Counti64(17)));
        Check.Result(1610, "Sve2.ShiftLeftLogicalSaturate(Vector<ulong>, Vector<long>)", hash);
    }

    private static void M1611()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftLeftLogicalSaturate(In.Vu16(0), In.Counti16(1)));
        hash = Hash.Add(hash, Sve2.ShiftLeftLogicalSaturate(In.Vu16(11), In.Counti16(17)));
        Check.Result(1611, "Sve2.ShiftLeftLogicalSaturate(Vector<ushort>, Vector<short>)", hash);
    }

    private static void M1612()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftLeftLogicalSaturateUnsigned(In.Vi32(0), 22));
        hash = Hash.Add(hash, Sve2.ShiftLeftLogicalSaturateUnsigned(In.Vi32(11), 1));
        Check.Result(1612, "Sve2.ShiftLeftLogicalSaturateUnsigned(Vector<int>, byte)", hash);
    }

    private static void M1613()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftLeftLogicalSaturateUnsigned(In.Vi64(0), 45));
        hash = Hash.Add(hash, Sve2.ShiftLeftLogicalSaturateUnsigned(In.Vi64(11), 1));
        Check.Result(1613, "Sve2.ShiftLeftLogicalSaturateUnsigned(Vector<long>, byte)", hash);
    }

    private static void M1614()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftLeftLogicalSaturateUnsigned(In.Vi8(0), 7));
        hash = Hash.Add(hash, Sve2.ShiftLeftLogicalSaturateUnsigned(In.Vi8(11), 1));
        Check.Result(1614, "Sve2.ShiftLeftLogicalSaturateUnsigned(Vector<sbyte>, byte)", hash);
    }

    private static void M1615()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftLeftLogicalSaturateUnsigned(In.Vi16(0), 10));
        hash = Hash.Add(hash, Sve2.ShiftLeftLogicalSaturateUnsigned(In.Vi16(11), 1));
        Check.Result(1615, "Sve2.ShiftLeftLogicalSaturateUnsigned(Vector<short>, byte)", hash);
    }

    private static void M1616()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftLeftLogicalWideningEven(In.Vu8(0), 7));
        hash = Hash.Add(hash, Sve2.ShiftLeftLogicalWideningEven(In.Vu8(11), 1));
        Check.Result(1616, "Sve2.ShiftLeftLogicalWideningEven(Vector<byte>, byte)", hash);
    }

    private static void M1617()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftLeftLogicalWideningEven(In.Vi32(0), 22));
        hash = Hash.Add(hash, Sve2.ShiftLeftLogicalWideningEven(In.Vi32(11), 1));
        Check.Result(1617, "Sve2.ShiftLeftLogicalWideningEven(Vector<int>, byte)", hash);
    }

    private static void M1618()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftLeftLogicalWideningEven(In.Vi8(0), 7));
        hash = Hash.Add(hash, Sve2.ShiftLeftLogicalWideningEven(In.Vi8(11), 1));
        Check.Result(1618, "Sve2.ShiftLeftLogicalWideningEven(Vector<sbyte>, byte)", hash);
    }

    private static void M1619()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftLeftLogicalWideningEven(In.Vi16(0), 10));
        hash = Hash.Add(hash, Sve2.ShiftLeftLogicalWideningEven(In.Vi16(11), 1));
        Check.Result(1619, "Sve2.ShiftLeftLogicalWideningEven(Vector<short>, byte)", hash);
    }

    private static void M1620()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftLeftLogicalWideningEven(In.Vu32(0), 22));
        hash = Hash.Add(hash, Sve2.ShiftLeftLogicalWideningEven(In.Vu32(11), 1));
        Check.Result(1620, "Sve2.ShiftLeftLogicalWideningEven(Vector<uint>, byte)", hash);
    }

    private static void M1621()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftLeftLogicalWideningEven(In.Vu16(0), 10));
        hash = Hash.Add(hash, Sve2.ShiftLeftLogicalWideningEven(In.Vu16(11), 1));
        Check.Result(1621, "Sve2.ShiftLeftLogicalWideningEven(Vector<ushort>, byte)", hash);
    }

    private static void M1622()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftLeftLogicalWideningOdd(In.Vu8(0), 7));
        hash = Hash.Add(hash, Sve2.ShiftLeftLogicalWideningOdd(In.Vu8(11), 1));
        Check.Result(1622, "Sve2.ShiftLeftLogicalWideningOdd(Vector<byte>, byte)", hash);
    }

    private static void M1623()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftLeftLogicalWideningOdd(In.Vi32(0), 22));
        hash = Hash.Add(hash, Sve2.ShiftLeftLogicalWideningOdd(In.Vi32(11), 1));
        Check.Result(1623, "Sve2.ShiftLeftLogicalWideningOdd(Vector<int>, byte)", hash);
    }

    private static void M1624()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftLeftLogicalWideningOdd(In.Vi8(0), 7));
        hash = Hash.Add(hash, Sve2.ShiftLeftLogicalWideningOdd(In.Vi8(11), 1));
        Check.Result(1624, "Sve2.ShiftLeftLogicalWideningOdd(Vector<sbyte>, byte)", hash);
    }

    private static void M1625()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftLeftLogicalWideningOdd(In.Vi16(0), 10));
        hash = Hash.Add(hash, Sve2.ShiftLeftLogicalWideningOdd(In.Vi16(11), 1));
        Check.Result(1625, "Sve2.ShiftLeftLogicalWideningOdd(Vector<short>, byte)", hash);
    }

    private static void M1626()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftLeftLogicalWideningOdd(In.Vu32(0), 22));
        hash = Hash.Add(hash, Sve2.ShiftLeftLogicalWideningOdd(In.Vu32(11), 1));
        Check.Result(1626, "Sve2.ShiftLeftLogicalWideningOdd(Vector<uint>, byte)", hash);
    }

    private static void M1627()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftLeftLogicalWideningOdd(In.Vu16(0), 10));
        hash = Hash.Add(hash, Sve2.ShiftLeftLogicalWideningOdd(In.Vu16(11), 1));
        Check.Result(1627, "Sve2.ShiftLeftLogicalWideningOdd(Vector<ushort>, byte)", hash);
    }

    private static void M1628()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftLogicalRounded(In.Vu8(0), In.Counti8(1)));
        hash = Hash.Add(hash, Sve2.ShiftLogicalRounded(In.Vu8(11), In.Counti8(17)));
        Check.Result(1628, "Sve2.ShiftLogicalRounded(Vector<byte>, Vector<sbyte>)", hash);
    }

    private static void M1629()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftLogicalRounded(In.Vu32(0), In.Counti32(1)));
        hash = Hash.Add(hash, Sve2.ShiftLogicalRounded(In.Vu32(11), In.Counti32(17)));
        Check.Result(1629, "Sve2.ShiftLogicalRounded(Vector<uint>, Vector<int>)", hash);
    }

    private static void M1630()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftLogicalRounded(In.Vu64(0), In.Counti64(1)));
        hash = Hash.Add(hash, Sve2.ShiftLogicalRounded(In.Vu64(11), In.Counti64(17)));
        Check.Result(1630, "Sve2.ShiftLogicalRounded(Vector<ulong>, Vector<long>)", hash);
    }

    private static void M1631()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftLogicalRounded(In.Vu16(0), In.Counti16(1)));
        hash = Hash.Add(hash, Sve2.ShiftLogicalRounded(In.Vu16(11), In.Counti16(17)));
        Check.Result(1631, "Sve2.ShiftLogicalRounded(Vector<ushort>, Vector<short>)", hash);
    }

    private static void M1632()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftLogicalRoundedSaturate(In.Vu8(0), In.Counti8(1)));
        hash = Hash.Add(hash, Sve2.ShiftLogicalRoundedSaturate(In.Vu8(11), In.Counti8(17)));
        Check.Result(1632, "Sve2.ShiftLogicalRoundedSaturate(Vector<byte>, Vector<sbyte>)", hash);
    }

    private static void M1633()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftLogicalRoundedSaturate(In.Vu32(0), In.Counti32(1)));
        hash = Hash.Add(hash, Sve2.ShiftLogicalRoundedSaturate(In.Vu32(11), In.Counti32(17)));
        Check.Result(1633, "Sve2.ShiftLogicalRoundedSaturate(Vector<uint>, Vector<int>)", hash);
    }

    private static void M1634()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftLogicalRoundedSaturate(In.Vu64(0), In.Counti64(1)));
        hash = Hash.Add(hash, Sve2.ShiftLogicalRoundedSaturate(In.Vu64(11), In.Counti64(17)));
        Check.Result(1634, "Sve2.ShiftLogicalRoundedSaturate(Vector<ulong>, Vector<long>)", hash);
    }

    private static void M1635()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftLogicalRoundedSaturate(In.Vu16(0), In.Counti16(1)));
        hash = Hash.Add(hash, Sve2.ShiftLogicalRoundedSaturate(In.Vu16(11), In.Counti16(17)));
        Check.Result(1635, "Sve2.ShiftLogicalRoundedSaturate(Vector<ushort>, Vector<short>)", hash);
    }

    private static void M1636()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightAndInsert(In.Vu8(0), In.Vu8(7), 5));
        hash = Hash.Add(hash, Sve2.ShiftRightAndInsert(In.Vu8(11), In.Vu8(18), 2));
        Check.Result(1636, "Sve2.ShiftRightAndInsert(Vector<byte>, Vector<byte>, byte)", hash);
    }

    private static void M1637()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightAndInsert(In.Vi32(0), In.Vi32(7), 22));
        hash = Hash.Add(hash, Sve2.ShiftRightAndInsert(In.Vi32(11), In.Vi32(18), 2));
        Check.Result(1637, "Sve2.ShiftRightAndInsert(Vector<int>, Vector<int>, byte)", hash);
    }

    private static void M1638()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightAndInsert(In.Vi64(0), In.Vi64(7), 45));
        hash = Hash.Add(hash, Sve2.ShiftRightAndInsert(In.Vi64(11), In.Vi64(18), 2));
        Check.Result(1638, "Sve2.ShiftRightAndInsert(Vector<long>, Vector<long>, byte)", hash);
    }

    private static void M1639()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightAndInsert(In.Vi8(0), In.Vi8(7), 5));
        hash = Hash.Add(hash, Sve2.ShiftRightAndInsert(In.Vi8(11), In.Vi8(18), 2));
        Check.Result(1639, "Sve2.ShiftRightAndInsert(Vector<sbyte>, Vector<sbyte>, byte)", hash);
    }

    private static void M1640()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightAndInsert(In.Vi16(0), In.Vi16(7), 11));
        hash = Hash.Add(hash, Sve2.ShiftRightAndInsert(In.Vi16(11), In.Vi16(18), 2));
        Check.Result(1640, "Sve2.ShiftRightAndInsert(Vector<short>, Vector<short>, byte)", hash);
    }

    private static void M1641()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightAndInsert(In.Vu32(0), In.Vu32(7), 22));
        hash = Hash.Add(hash, Sve2.ShiftRightAndInsert(In.Vu32(11), In.Vu32(18), 2));
        Check.Result(1641, "Sve2.ShiftRightAndInsert(Vector<uint>, Vector<uint>, byte)", hash);
    }

    private static void M1642()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightAndInsert(In.Vu64(0), In.Vu64(7), 45));
        hash = Hash.Add(hash, Sve2.ShiftRightAndInsert(In.Vu64(11), In.Vu64(18), 2));
        Check.Result(1642, "Sve2.ShiftRightAndInsert(Vector<ulong>, Vector<ulong>, byte)", hash);
    }

    private static void M1643()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightAndInsert(In.Vu16(0), In.Vu16(7), 11));
        hash = Hash.Add(hash, Sve2.ShiftRightAndInsert(In.Vu16(11), In.Vu16(18), 2));
        Check.Result(1643, "Sve2.ShiftRightAndInsert(Vector<ushort>, Vector<ushort>, byte)", hash);
    }

    private static void M1644()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightArithmeticAdd(In.Vi32(0), In.Vi32(7), 22));
        hash = Hash.Add(hash, Sve2.ShiftRightArithmeticAdd(In.Vi32(11), In.Vi32(18), 2));
        Check.Result(1644, "Sve2.ShiftRightArithmeticAdd(Vector<int>, Vector<int>, byte)", hash);
    }

    private static void M1645()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightArithmeticAdd(In.Vi64(0), In.Vi64(7), 45));
        hash = Hash.Add(hash, Sve2.ShiftRightArithmeticAdd(In.Vi64(11), In.Vi64(18), 2));
        Check.Result(1645, "Sve2.ShiftRightArithmeticAdd(Vector<long>, Vector<long>, byte)", hash);
    }

    private static void M1646()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightArithmeticAdd(In.Vi8(0), In.Vi8(7), 5));
        hash = Hash.Add(hash, Sve2.ShiftRightArithmeticAdd(In.Vi8(11), In.Vi8(18), 2));
        Check.Result(1646, "Sve2.ShiftRightArithmeticAdd(Vector<sbyte>, Vector<sbyte>, byte)", hash);
    }

    private static void M1647()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightArithmeticAdd(In.Vi16(0), In.Vi16(7), 11));
        hash = Hash.Add(hash, Sve2.ShiftRightArithmeticAdd(In.Vi16(11), In.Vi16(18), 2));
        Check.Result(1647, "Sve2.ShiftRightArithmeticAdd(Vector<short>, Vector<short>, byte)", hash);
    }

    private static void M1648()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightArithmeticNarrowingSaturateEven(In.Vi32(0), 11));
        hash = Hash.Add(hash, Sve2.ShiftRightArithmeticNarrowingSaturateEven(In.Vi32(11), 2));
        Check.Result(1648, "Sve2.ShiftRightArithmeticNarrowingSaturateEven(Vector<int>, byte)", hash);
    }

    private static void M1649()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightArithmeticNarrowingSaturateEven(In.Vi64(0), 22));
        hash = Hash.Add(hash, Sve2.ShiftRightArithmeticNarrowingSaturateEven(In.Vi64(11), 2));
        Check.Result(1649, "Sve2.ShiftRightArithmeticNarrowingSaturateEven(Vector<long>, byte)", hash);
    }

    private static void M1650()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightArithmeticNarrowingSaturateEven(In.Vi16(0), 5));
        hash = Hash.Add(hash, Sve2.ShiftRightArithmeticNarrowingSaturateEven(In.Vi16(11), 2));
        Check.Result(1650, "Sve2.ShiftRightArithmeticNarrowingSaturateEven(Vector<short>, byte)", hash);
    }

    private static void M1651()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightArithmeticNarrowingSaturateOdd(In.Vi32(0), In.Vi64(7), 22));
        hash = Hash.Add(hash, Sve2.ShiftRightArithmeticNarrowingSaturateOdd(In.Vi32(11), In.Vi64(18), 2));
        Check.Result(1651, "Sve2.ShiftRightArithmeticNarrowingSaturateOdd(Vector<int>, Vector<long>, byte)", hash);
    }

    private static void M1652()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightArithmeticNarrowingSaturateOdd(In.Vi8(0), In.Vi16(7), 5));
        hash = Hash.Add(hash, Sve2.ShiftRightArithmeticNarrowingSaturateOdd(In.Vi8(11), In.Vi16(18), 2));
        Check.Result(1652, "Sve2.ShiftRightArithmeticNarrowingSaturateOdd(Vector<sbyte>, Vector<short>, byte)", hash);
    }

    private static void M1653()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightArithmeticNarrowingSaturateOdd(In.Vi16(0), In.Vi32(7), 11));
        hash = Hash.Add(hash, Sve2.ShiftRightArithmeticNarrowingSaturateOdd(In.Vi16(11), In.Vi32(18), 2));
        Check.Result(1653, "Sve2.ShiftRightArithmeticNarrowingSaturateOdd(Vector<short>, Vector<int>, byte)", hash);
    }

    private static void M1654()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightArithmeticNarrowingSaturateUnsignedEven(In.Vi32(0), 11));
        hash = Hash.Add(hash, Sve2.ShiftRightArithmeticNarrowingSaturateUnsignedEven(In.Vi32(11), 2));
        Check.Result(1654, "Sve2.ShiftRightArithmeticNarrowingSaturateUnsignedEven(Vector<int>, byte)", hash);
    }

    private static void M1655()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightArithmeticNarrowingSaturateUnsignedEven(In.Vi64(0), 22));
        hash = Hash.Add(hash, Sve2.ShiftRightArithmeticNarrowingSaturateUnsignedEven(In.Vi64(11), 2));
        Check.Result(1655, "Sve2.ShiftRightArithmeticNarrowingSaturateUnsignedEven(Vector<long>, byte)", hash);
    }

    private static void M1656()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightArithmeticNarrowingSaturateUnsignedEven(In.Vi16(0), 5));
        hash = Hash.Add(hash, Sve2.ShiftRightArithmeticNarrowingSaturateUnsignedEven(In.Vi16(11), 2));
        Check.Result(1656, "Sve2.ShiftRightArithmeticNarrowingSaturateUnsignedEven(Vector<short>, byte)", hash);
    }

    private static void M1657()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightArithmeticNarrowingSaturateUnsignedOdd(In.Vu8(0), In.Vi16(7), 5));
        hash = Hash.Add(hash, Sve2.ShiftRightArithmeticNarrowingSaturateUnsignedOdd(In.Vu8(11), In.Vi16(18), 2));
        Check.Result(1657, "Sve2.ShiftRightArithmeticNarrowingSaturateUnsignedOdd(Vector<byte>, Vector<short>, byte)", hash);
    }

    private static void M1658()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightArithmeticNarrowingSaturateUnsignedOdd(In.Vu32(0), In.Vi64(7), 22));
        hash = Hash.Add(hash, Sve2.ShiftRightArithmeticNarrowingSaturateUnsignedOdd(In.Vu32(11), In.Vi64(18), 2));
        Check.Result(1658, "Sve2.ShiftRightArithmeticNarrowingSaturateUnsignedOdd(Vector<uint>, Vector<long>, byte)", hash);
    }

    private static void M1659()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightArithmeticNarrowingSaturateUnsignedOdd(In.Vu16(0), In.Vi32(7), 11));
        hash = Hash.Add(hash, Sve2.ShiftRightArithmeticNarrowingSaturateUnsignedOdd(In.Vu16(11), In.Vi32(18), 2));
        Check.Result(1659, "Sve2.ShiftRightArithmeticNarrowingSaturateUnsignedOdd(Vector<ushort>, Vector<int>, byte)", hash);
    }

    private static void M1660()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightArithmeticRounded(In.Vi32(0), 22));
        hash = Hash.Add(hash, Sve2.ShiftRightArithmeticRounded(In.Vi32(11), 2));
        Check.Result(1660, "Sve2.ShiftRightArithmeticRounded(Vector<int>, byte)", hash);
    }

    private static void M1661()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightArithmeticRounded(In.Vi64(0), 45));
        hash = Hash.Add(hash, Sve2.ShiftRightArithmeticRounded(In.Vi64(11), 2));
        Check.Result(1661, "Sve2.ShiftRightArithmeticRounded(Vector<long>, byte)", hash);
    }

    private static void M1662()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightArithmeticRounded(In.Vi8(0), 5));
        hash = Hash.Add(hash, Sve2.ShiftRightArithmeticRounded(In.Vi8(11), 2));
        Check.Result(1662, "Sve2.ShiftRightArithmeticRounded(Vector<sbyte>, byte)", hash);
    }

    private static void M1663()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightArithmeticRounded(In.Vi16(0), 11));
        hash = Hash.Add(hash, Sve2.ShiftRightArithmeticRounded(In.Vi16(11), 2));
        Check.Result(1663, "Sve2.ShiftRightArithmeticRounded(Vector<short>, byte)", hash);
    }

    private static void M1664()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightArithmeticRoundedAdd(In.Vi32(0), In.Vi32(7), 22));
        hash = Hash.Add(hash, Sve2.ShiftRightArithmeticRoundedAdd(In.Vi32(11), In.Vi32(18), 2));
        Check.Result(1664, "Sve2.ShiftRightArithmeticRoundedAdd(Vector<int>, Vector<int>, byte)", hash);
    }

    private static void M1665()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightArithmeticRoundedAdd(In.Vi64(0), In.Vi64(7), 45));
        hash = Hash.Add(hash, Sve2.ShiftRightArithmeticRoundedAdd(In.Vi64(11), In.Vi64(18), 2));
        Check.Result(1665, "Sve2.ShiftRightArithmeticRoundedAdd(Vector<long>, Vector<long>, byte)", hash);
    }

    private static void M1666()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightArithmeticRoundedAdd(In.Vi8(0), In.Vi8(7), 5));
        hash = Hash.Add(hash, Sve2.ShiftRightArithmeticRoundedAdd(In.Vi8(11), In.Vi8(18), 2));
        Check.Result(1666, "Sve2.ShiftRightArithmeticRoundedAdd(Vector<sbyte>, Vector<sbyte>, byte)", hash);
    }

    private static void M1667()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightArithmeticRoundedAdd(In.Vi16(0), In.Vi16(7), 11));
        hash = Hash.Add(hash, Sve2.ShiftRightArithmeticRoundedAdd(In.Vi16(11), In.Vi16(18), 2));
        Check.Result(1667, "Sve2.ShiftRightArithmeticRoundedAdd(Vector<short>, Vector<short>, byte)", hash);
    }

    private static void M1668()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightArithmeticRoundedNarrowingSaturateEven(In.Vi32(0), 11));
        hash = Hash.Add(hash, Sve2.ShiftRightArithmeticRoundedNarrowingSaturateEven(In.Vi32(11), 2));
        Check.Result(1668, "Sve2.ShiftRightArithmeticRoundedNarrowingSaturateEven(Vector<int>, byte)", hash);
    }

    private static void M1669()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightArithmeticRoundedNarrowingSaturateEven(In.Vi64(0), 22));
        hash = Hash.Add(hash, Sve2.ShiftRightArithmeticRoundedNarrowingSaturateEven(In.Vi64(11), 2));
        Check.Result(1669, "Sve2.ShiftRightArithmeticRoundedNarrowingSaturateEven(Vector<long>, byte)", hash);
    }

    private static void M1670()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightArithmeticRoundedNarrowingSaturateEven(In.Vi16(0), 5));
        hash = Hash.Add(hash, Sve2.ShiftRightArithmeticRoundedNarrowingSaturateEven(In.Vi16(11), 2));
        Check.Result(1670, "Sve2.ShiftRightArithmeticRoundedNarrowingSaturateEven(Vector<short>, byte)", hash);
    }

    private static void M1671()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightArithmeticRoundedNarrowingSaturateOdd(In.Vi32(0), In.Vi64(7), 22));
        hash = Hash.Add(hash, Sve2.ShiftRightArithmeticRoundedNarrowingSaturateOdd(In.Vi32(11), In.Vi64(18), 2));
        Check.Result(1671, "Sve2.ShiftRightArithmeticRoundedNarrowingSaturateOdd(Vector<int>, Vector<long>, byte)", hash);
    }

    private static void M1672()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightArithmeticRoundedNarrowingSaturateOdd(In.Vi8(0), In.Vi16(7), 5));
        hash = Hash.Add(hash, Sve2.ShiftRightArithmeticRoundedNarrowingSaturateOdd(In.Vi8(11), In.Vi16(18), 2));
        Check.Result(1672, "Sve2.ShiftRightArithmeticRoundedNarrowingSaturateOdd(Vector<sbyte>, Vector<short>, byte)", hash);
    }

    private static void M1673()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightArithmeticRoundedNarrowingSaturateOdd(In.Vi16(0), In.Vi32(7), 11));
        hash = Hash.Add(hash, Sve2.ShiftRightArithmeticRoundedNarrowingSaturateOdd(In.Vi16(11), In.Vi32(18), 2));
        Check.Result(1673, "Sve2.ShiftRightArithmeticRoundedNarrowingSaturateOdd(Vector<short>, Vector<int>, byte)", hash);
    }

    private static void M1674()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightArithmeticRoundedNarrowingSaturateUnsignedEven(In.Vi32(0), 11));
        hash = Hash.Add(hash, Sve2.ShiftRightArithmeticRoundedNarrowingSaturateUnsignedEven(In.Vi32(11), 2));
        Check.Result(1674, "Sve2.ShiftRightArithmeticRoundedNarrowingSaturateUnsignedEven(Vector<int>, byte)", hash);
    }

    private static void M1675()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightArithmeticRoundedNarrowingSaturateUnsignedEven(In.Vi64(0), 22));
        hash = Hash.Add(hash, Sve2.ShiftRightArithmeticRoundedNarrowingSaturateUnsignedEven(In.Vi64(11), 2));
        Check.Result(1675, "Sve2.ShiftRightArithmeticRoundedNarrowingSaturateUnsignedEven(Vector<long>, byte)", hash);
    }

    private static void M1676()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightArithmeticRoundedNarrowingSaturateUnsignedEven(In.Vi16(0), 5));
        hash = Hash.Add(hash, Sve2.ShiftRightArithmeticRoundedNarrowingSaturateUnsignedEven(In.Vi16(11), 2));
        Check.Result(1676, "Sve2.ShiftRightArithmeticRoundedNarrowingSaturateUnsignedEven(Vector<short>, byte)", hash);
    }

    private static void M1677()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightArithmeticRoundedNarrowingSaturateUnsignedOdd(In.Vu8(0), In.Vi16(7), 5));
        hash = Hash.Add(hash, Sve2.ShiftRightArithmeticRoundedNarrowingSaturateUnsignedOdd(In.Vu8(11), In.Vi16(18), 2));
        Check.Result(1677, "Sve2.ShiftRightArithmeticRoundedNarrowingSaturateUnsignedOdd(Vector<byte>, Vector<short>, byte)", hash);
    }

    private static void M1678()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightArithmeticRoundedNarrowingSaturateUnsignedOdd(In.Vu32(0), In.Vi64(7), 22));
        hash = Hash.Add(hash, Sve2.ShiftRightArithmeticRoundedNarrowingSaturateUnsignedOdd(In.Vu32(11), In.Vi64(18), 2));
        Check.Result(1678, "Sve2.ShiftRightArithmeticRoundedNarrowingSaturateUnsignedOdd(Vector<uint>, Vector<long>, byte)", hash);
    }

    private static void M1679()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightArithmeticRoundedNarrowingSaturateUnsignedOdd(In.Vu16(0), In.Vi32(7), 11));
        hash = Hash.Add(hash, Sve2.ShiftRightArithmeticRoundedNarrowingSaturateUnsignedOdd(In.Vu16(11), In.Vi32(18), 2));
        Check.Result(1679, "Sve2.ShiftRightArithmeticRoundedNarrowingSaturateUnsignedOdd(Vector<ushort>, Vector<int>, byte)", hash);
    }

    private static void M1680()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalAdd(In.Vu8(0), In.Vu8(7), 5));
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalAdd(In.Vu8(11), In.Vu8(18), 2));
        Check.Result(1680, "Sve2.ShiftRightLogicalAdd(Vector<byte>, Vector<byte>, byte)", hash);
    }

    private static void M1681()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalAdd(In.Vu32(0), In.Vu32(7), 22));
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalAdd(In.Vu32(11), In.Vu32(18), 2));
        Check.Result(1681, "Sve2.ShiftRightLogicalAdd(Vector<uint>, Vector<uint>, byte)", hash);
    }

    private static void M1682()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalAdd(In.Vu64(0), In.Vu64(7), 45));
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalAdd(In.Vu64(11), In.Vu64(18), 2));
        Check.Result(1682, "Sve2.ShiftRightLogicalAdd(Vector<ulong>, Vector<ulong>, byte)", hash);
    }

    private static void M1683()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalAdd(In.Vu16(0), In.Vu16(7), 11));
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalAdd(In.Vu16(11), In.Vu16(18), 2));
        Check.Result(1683, "Sve2.ShiftRightLogicalAdd(Vector<ushort>, Vector<ushort>, byte)", hash);
    }

    private static void M1684()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalNarrowingEven(In.Vi32(0), 11));
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalNarrowingEven(In.Vi32(11), 2));
        Check.Result(1684, "Sve2.ShiftRightLogicalNarrowingEven(Vector<int>, byte)", hash);
    }

    private static void M1685()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalNarrowingEven(In.Vi64(0), 22));
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalNarrowingEven(In.Vi64(11), 2));
        Check.Result(1685, "Sve2.ShiftRightLogicalNarrowingEven(Vector<long>, byte)", hash);
    }

    private static void M1686()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalNarrowingEven(In.Vi16(0), 5));
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalNarrowingEven(In.Vi16(11), 2));
        Check.Result(1686, "Sve2.ShiftRightLogicalNarrowingEven(Vector<short>, byte)", hash);
    }

    private static void M1687()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalNarrowingEven(In.Vu32(0), 11));
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalNarrowingEven(In.Vu32(11), 2));
        Check.Result(1687, "Sve2.ShiftRightLogicalNarrowingEven(Vector<uint>, byte)", hash);
    }

    private static void M1688()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalNarrowingEven(In.Vu64(0), 22));
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalNarrowingEven(In.Vu64(11), 2));
        Check.Result(1688, "Sve2.ShiftRightLogicalNarrowingEven(Vector<ulong>, byte)", hash);
    }

    private static void M1689()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalNarrowingEven(In.Vu16(0), 5));
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalNarrowingEven(In.Vu16(11), 2));
        Check.Result(1689, "Sve2.ShiftRightLogicalNarrowingEven(Vector<ushort>, byte)", hash);
    }

    private static void M1690()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalNarrowingOdd(In.Vu8(0), In.Vu16(7), 5));
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalNarrowingOdd(In.Vu8(11), In.Vu16(18), 2));
        Check.Result(1690, "Sve2.ShiftRightLogicalNarrowingOdd(Vector<byte>, Vector<ushort>, byte)", hash);
    }

    private static void M1691()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalNarrowingOdd(In.Vi32(0), In.Vi64(7), 22));
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalNarrowingOdd(In.Vi32(11), In.Vi64(18), 2));
        Check.Result(1691, "Sve2.ShiftRightLogicalNarrowingOdd(Vector<int>, Vector<long>, byte)", hash);
    }

    private static void M1692()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalNarrowingOdd(In.Vi8(0), In.Vi16(7), 5));
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalNarrowingOdd(In.Vi8(11), In.Vi16(18), 2));
        Check.Result(1692, "Sve2.ShiftRightLogicalNarrowingOdd(Vector<sbyte>, Vector<short>, byte)", hash);
    }

    private static void M1693()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalNarrowingOdd(In.Vi16(0), In.Vi32(7), 11));
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalNarrowingOdd(In.Vi16(11), In.Vi32(18), 2));
        Check.Result(1693, "Sve2.ShiftRightLogicalNarrowingOdd(Vector<short>, Vector<int>, byte)", hash);
    }

    private static void M1694()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalNarrowingOdd(In.Vu32(0), In.Vu64(7), 22));
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalNarrowingOdd(In.Vu32(11), In.Vu64(18), 2));
        Check.Result(1694, "Sve2.ShiftRightLogicalNarrowingOdd(Vector<uint>, Vector<ulong>, byte)", hash);
    }

    private static void M1695()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalNarrowingOdd(In.Vu16(0), In.Vu32(7), 11));
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalNarrowingOdd(In.Vu16(11), In.Vu32(18), 2));
        Check.Result(1695, "Sve2.ShiftRightLogicalNarrowingOdd(Vector<ushort>, Vector<uint>, byte)", hash);
    }

    private static void M1696()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalNarrowingSaturateEven(In.Vu32(0), 11));
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalNarrowingSaturateEven(In.Vu32(11), 2));
        Check.Result(1696, "Sve2.ShiftRightLogicalNarrowingSaturateEven(Vector<uint>, byte)", hash);
    }

    private static void M1697()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalNarrowingSaturateEven(In.Vu64(0), 22));
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalNarrowingSaturateEven(In.Vu64(11), 2));
        Check.Result(1697, "Sve2.ShiftRightLogicalNarrowingSaturateEven(Vector<ulong>, byte)", hash);
    }

    private static void M1698()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalNarrowingSaturateEven(In.Vu16(0), 5));
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalNarrowingSaturateEven(In.Vu16(11), 2));
        Check.Result(1698, "Sve2.ShiftRightLogicalNarrowingSaturateEven(Vector<ushort>, byte)", hash);
    }

    private static void M1699()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalNarrowingSaturateOdd(In.Vu8(0), In.Vu16(7), 5));
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalNarrowingSaturateOdd(In.Vu8(11), In.Vu16(18), 2));
        Check.Result(1699, "Sve2.ShiftRightLogicalNarrowingSaturateOdd(Vector<byte>, Vector<ushort>, byte)", hash);
    }

    private static void M1700()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalNarrowingSaturateOdd(In.Vu32(0), In.Vu64(7), 22));
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalNarrowingSaturateOdd(In.Vu32(11), In.Vu64(18), 2));
        Check.Result(1700, "Sve2.ShiftRightLogicalNarrowingSaturateOdd(Vector<uint>, Vector<ulong>, byte)", hash);
    }

    private static void M1701()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalNarrowingSaturateOdd(In.Vu16(0), In.Vu32(7), 11));
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalNarrowingSaturateOdd(In.Vu16(11), In.Vu32(18), 2));
        Check.Result(1701, "Sve2.ShiftRightLogicalNarrowingSaturateOdd(Vector<ushort>, Vector<uint>, byte)", hash);
    }

    private static void M1702()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalRounded(In.Vu8(0), 5));
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalRounded(In.Vu8(11), 2));
        Check.Result(1702, "Sve2.ShiftRightLogicalRounded(Vector<byte>, byte)", hash);
    }

    private static void M1703()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalRounded(In.Vu32(0), 22));
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalRounded(In.Vu32(11), 2));
        Check.Result(1703, "Sve2.ShiftRightLogicalRounded(Vector<uint>, byte)", hash);
    }

    private static void M1704()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalRounded(In.Vu64(0), 45));
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalRounded(In.Vu64(11), 2));
        Check.Result(1704, "Sve2.ShiftRightLogicalRounded(Vector<ulong>, byte)", hash);
    }

    private static void M1705()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalRounded(In.Vu16(0), 11));
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalRounded(In.Vu16(11), 2));
        Check.Result(1705, "Sve2.ShiftRightLogicalRounded(Vector<ushort>, byte)", hash);
    }

    private static void M1706()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalRoundedAdd(In.Vu8(0), In.Vu8(7), 5));
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalRoundedAdd(In.Vu8(11), In.Vu8(18), 2));
        Check.Result(1706, "Sve2.ShiftRightLogicalRoundedAdd(Vector<byte>, Vector<byte>, byte)", hash);
    }

    private static void M1707()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalRoundedAdd(In.Vu32(0), In.Vu32(7), 22));
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalRoundedAdd(In.Vu32(11), In.Vu32(18), 2));
        Check.Result(1707, "Sve2.ShiftRightLogicalRoundedAdd(Vector<uint>, Vector<uint>, byte)", hash);
    }

    private static void M1708()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalRoundedAdd(In.Vu64(0), In.Vu64(7), 45));
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalRoundedAdd(In.Vu64(11), In.Vu64(18), 2));
        Check.Result(1708, "Sve2.ShiftRightLogicalRoundedAdd(Vector<ulong>, Vector<ulong>, byte)", hash);
    }

    private static void M1709()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalRoundedAdd(In.Vu16(0), In.Vu16(7), 11));
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalRoundedAdd(In.Vu16(11), In.Vu16(18), 2));
        Check.Result(1709, "Sve2.ShiftRightLogicalRoundedAdd(Vector<ushort>, Vector<ushort>, byte)", hash);
    }

    private static void M1710()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalRoundedNarrowingEven(In.Vi32(0), 11));
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalRoundedNarrowingEven(In.Vi32(11), 2));
        Check.Result(1710, "Sve2.ShiftRightLogicalRoundedNarrowingEven(Vector<int>, byte)", hash);
    }

    private static void M1711()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalRoundedNarrowingEven(In.Vi64(0), 22));
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalRoundedNarrowingEven(In.Vi64(11), 2));
        Check.Result(1711, "Sve2.ShiftRightLogicalRoundedNarrowingEven(Vector<long>, byte)", hash);
    }

    private static void M1712()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalRoundedNarrowingEven(In.Vi16(0), 5));
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalRoundedNarrowingEven(In.Vi16(11), 2));
        Check.Result(1712, "Sve2.ShiftRightLogicalRoundedNarrowingEven(Vector<short>, byte)", hash);
    }

    private static void M1713()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalRoundedNarrowingEven(In.Vu32(0), 11));
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalRoundedNarrowingEven(In.Vu32(11), 2));
        Check.Result(1713, "Sve2.ShiftRightLogicalRoundedNarrowingEven(Vector<uint>, byte)", hash);
    }

    private static void M1714()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalRoundedNarrowingEven(In.Vu64(0), 22));
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalRoundedNarrowingEven(In.Vu64(11), 2));
        Check.Result(1714, "Sve2.ShiftRightLogicalRoundedNarrowingEven(Vector<ulong>, byte)", hash);
    }

    private static void M1715()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalRoundedNarrowingEven(In.Vu16(0), 5));
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalRoundedNarrowingEven(In.Vu16(11), 2));
        Check.Result(1715, "Sve2.ShiftRightLogicalRoundedNarrowingEven(Vector<ushort>, byte)", hash);
    }

    private static void M1716()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalRoundedNarrowingOdd(In.Vu8(0), In.Vu16(7), 5));
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalRoundedNarrowingOdd(In.Vu8(11), In.Vu16(18), 2));
        Check.Result(1716, "Sve2.ShiftRightLogicalRoundedNarrowingOdd(Vector<byte>, Vector<ushort>, byte)", hash);
    }

    private static void M1717()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalRoundedNarrowingOdd(In.Vi32(0), In.Vi64(7), 22));
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalRoundedNarrowingOdd(In.Vi32(11), In.Vi64(18), 2));
        Check.Result(1717, "Sve2.ShiftRightLogicalRoundedNarrowingOdd(Vector<int>, Vector<long>, byte)", hash);
    }

    private static void M1718()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalRoundedNarrowingOdd(In.Vi8(0), In.Vi16(7), 5));
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalRoundedNarrowingOdd(In.Vi8(11), In.Vi16(18), 2));
        Check.Result(1718, "Sve2.ShiftRightLogicalRoundedNarrowingOdd(Vector<sbyte>, Vector<short>, byte)", hash);
    }

    private static void M1719()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalRoundedNarrowingOdd(In.Vi16(0), In.Vi32(7), 11));
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalRoundedNarrowingOdd(In.Vi16(11), In.Vi32(18), 2));
        Check.Result(1719, "Sve2.ShiftRightLogicalRoundedNarrowingOdd(Vector<short>, Vector<int>, byte)", hash);
    }

    private static void M1720()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalRoundedNarrowingOdd(In.Vu32(0), In.Vu64(7), 22));
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalRoundedNarrowingOdd(In.Vu32(11), In.Vu64(18), 2));
        Check.Result(1720, "Sve2.ShiftRightLogicalRoundedNarrowingOdd(Vector<uint>, Vector<ulong>, byte)", hash);
    }

    private static void M1721()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalRoundedNarrowingOdd(In.Vu16(0), In.Vu32(7), 11));
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalRoundedNarrowingOdd(In.Vu16(11), In.Vu32(18), 2));
        Check.Result(1721, "Sve2.ShiftRightLogicalRoundedNarrowingOdd(Vector<ushort>, Vector<uint>, byte)", hash);
    }

    private static void M1722()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalRoundedNarrowingSaturateEven(In.Vu32(0), 11));
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalRoundedNarrowingSaturateEven(In.Vu32(11), 2));
        Check.Result(1722, "Sve2.ShiftRightLogicalRoundedNarrowingSaturateEven(Vector<uint>, byte)", hash);
    }

    private static void M1723()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalRoundedNarrowingSaturateEven(In.Vu64(0), 22));
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalRoundedNarrowingSaturateEven(In.Vu64(11), 2));
        Check.Result(1723, "Sve2.ShiftRightLogicalRoundedNarrowingSaturateEven(Vector<ulong>, byte)", hash);
    }

    private static void M1724()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalRoundedNarrowingSaturateEven(In.Vu16(0), 5));
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalRoundedNarrowingSaturateEven(In.Vu16(11), 2));
        Check.Result(1724, "Sve2.ShiftRightLogicalRoundedNarrowingSaturateEven(Vector<ushort>, byte)", hash);
    }

    private static void M1725()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalRoundedNarrowingSaturateOdd(In.Vu8(0), In.Vu16(7), 5));
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalRoundedNarrowingSaturateOdd(In.Vu8(11), In.Vu16(18), 2));
        Check.Result(1725, "Sve2.ShiftRightLogicalRoundedNarrowingSaturateOdd(Vector<byte>, Vector<ushort>, byte)", hash);
    }

    private static void M1726()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalRoundedNarrowingSaturateOdd(In.Vu32(0), In.Vu64(7), 22));
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalRoundedNarrowingSaturateOdd(In.Vu32(11), In.Vu64(18), 2));
        Check.Result(1726, "Sve2.ShiftRightLogicalRoundedNarrowingSaturateOdd(Vector<uint>, Vector<ulong>, byte)", hash);
    }

    private static void M1727()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalRoundedNarrowingSaturateOdd(In.Vu16(0), In.Vu32(7), 11));
        hash = Hash.Add(hash, Sve2.ShiftRightLogicalRoundedNarrowingSaturateOdd(In.Vu16(11), In.Vu32(18), 2));
        Check.Result(1727, "Sve2.ShiftRightLogicalRoundedNarrowingSaturateOdd(Vector<ushort>, Vector<uint>, byte)", hash);
    }

    private static void M1728()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SubtractBorrowWideningEven(In.Vu32(0), In.Vu32(7), In.Vu32(14)));
        hash = Hash.Add(hash, Sve2.SubtractBorrowWideningEven(In.Vu32(11), In.Vu32(18), In.Vu32(25)));
        Check.Result(1728, "Sve2.SubtractBorrowWideningEven(Vector<uint>, Vector<uint>, Vector<uint>)", hash);
    }

    private static void M1729()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SubtractBorrowWideningEven(In.Vu64(0), In.Vu64(7), In.Vu64(14)));
        hash = Hash.Add(hash, Sve2.SubtractBorrowWideningEven(In.Vu64(11), In.Vu64(18), In.Vu64(25)));
        Check.Result(1729, "Sve2.SubtractBorrowWideningEven(Vector<ulong>, Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M1730()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SubtractBorrowWideningOdd(In.Vu32(0), In.Vu32(7), In.Vu32(14)));
        hash = Hash.Add(hash, Sve2.SubtractBorrowWideningOdd(In.Vu32(11), In.Vu32(18), In.Vu32(25)));
        Check.Result(1730, "Sve2.SubtractBorrowWideningOdd(Vector<uint>, Vector<uint>, Vector<uint>)", hash);
    }

    private static void M1731()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SubtractBorrowWideningOdd(In.Vu64(0), In.Vu64(7), In.Vu64(14)));
        hash = Hash.Add(hash, Sve2.SubtractBorrowWideningOdd(In.Vu64(11), In.Vu64(18), In.Vu64(25)));
        Check.Result(1731, "Sve2.SubtractBorrowWideningOdd(Vector<ulong>, Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M1732()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SubtractHighNarrowingEven(In.Vi32(0), In.Vi32(7)));
        hash = Hash.Add(hash, Sve2.SubtractHighNarrowingEven(In.Vi32(11), In.Vi32(18)));
        Check.Result(1732, "Sve2.SubtractHighNarrowingEven(Vector<int>, Vector<int>)", hash);
    }

    private static void M1733()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SubtractHighNarrowingEven(In.Vi64(0), In.Vi64(7)));
        hash = Hash.Add(hash, Sve2.SubtractHighNarrowingEven(In.Vi64(11), In.Vi64(18)));
        Check.Result(1733, "Sve2.SubtractHighNarrowingEven(Vector<long>, Vector<long>)", hash);
    }

    private static void M1734()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SubtractHighNarrowingEven(In.Vi16(0), In.Vi16(7)));
        hash = Hash.Add(hash, Sve2.SubtractHighNarrowingEven(In.Vi16(11), In.Vi16(18)));
        Check.Result(1734, "Sve2.SubtractHighNarrowingEven(Vector<short>, Vector<short>)", hash);
    }

    private static void M1735()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SubtractHighNarrowingEven(In.Vu32(0), In.Vu32(7)));
        hash = Hash.Add(hash, Sve2.SubtractHighNarrowingEven(In.Vu32(11), In.Vu32(18)));
        Check.Result(1735, "Sve2.SubtractHighNarrowingEven(Vector<uint>, Vector<uint>)", hash);
    }

    private static void M1736()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SubtractHighNarrowingEven(In.Vu64(0), In.Vu64(7)));
        hash = Hash.Add(hash, Sve2.SubtractHighNarrowingEven(In.Vu64(11), In.Vu64(18)));
        Check.Result(1736, "Sve2.SubtractHighNarrowingEven(Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M1737()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SubtractHighNarrowingEven(In.Vu16(0), In.Vu16(7)));
        hash = Hash.Add(hash, Sve2.SubtractHighNarrowingEven(In.Vu16(11), In.Vu16(18)));
        Check.Result(1737, "Sve2.SubtractHighNarrowingEven(Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M1738()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SubtractHighNarrowingOdd(In.Vu8(0), In.Vu16(7), In.Vu16(14)));
        hash = Hash.Add(hash, Sve2.SubtractHighNarrowingOdd(In.Vu8(11), In.Vu16(18), In.Vu16(25)));
        Check.Result(1738, "Sve2.SubtractHighNarrowingOdd(Vector<byte>, Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M1739()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SubtractHighNarrowingOdd(In.Vi32(0), In.Vi64(7), In.Vi64(14)));
        hash = Hash.Add(hash, Sve2.SubtractHighNarrowingOdd(In.Vi32(11), In.Vi64(18), In.Vi64(25)));
        Check.Result(1739, "Sve2.SubtractHighNarrowingOdd(Vector<int>, Vector<long>, Vector<long>)", hash);
    }

    private static void M1740()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SubtractHighNarrowingOdd(In.Vi8(0), In.Vi16(7), In.Vi16(14)));
        hash = Hash.Add(hash, Sve2.SubtractHighNarrowingOdd(In.Vi8(11), In.Vi16(18), In.Vi16(25)));
        Check.Result(1740, "Sve2.SubtractHighNarrowingOdd(Vector<sbyte>, Vector<short>, Vector<short>)", hash);
    }

    private static void M1741()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SubtractHighNarrowingOdd(In.Vi16(0), In.Vi32(7), In.Vi32(14)));
        hash = Hash.Add(hash, Sve2.SubtractHighNarrowingOdd(In.Vi16(11), In.Vi32(18), In.Vi32(25)));
        Check.Result(1741, "Sve2.SubtractHighNarrowingOdd(Vector<short>, Vector<int>, Vector<int>)", hash);
    }

    private static void M1742()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SubtractHighNarrowingOdd(In.Vu32(0), In.Vu64(7), In.Vu64(14)));
        hash = Hash.Add(hash, Sve2.SubtractHighNarrowingOdd(In.Vu32(11), In.Vu64(18), In.Vu64(25)));
        Check.Result(1742, "Sve2.SubtractHighNarrowingOdd(Vector<uint>, Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M1743()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SubtractHighNarrowingOdd(In.Vu16(0), In.Vu32(7), In.Vu32(14)));
        hash = Hash.Add(hash, Sve2.SubtractHighNarrowingOdd(In.Vu16(11), In.Vu32(18), In.Vu32(25)));
        Check.Result(1743, "Sve2.SubtractHighNarrowingOdd(Vector<ushort>, Vector<uint>, Vector<uint>)", hash);
    }

    private static void M1744()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SubtractRoundedHighNarrowingEven(In.Vi32(0), In.Vi32(7)));
        hash = Hash.Add(hash, Sve2.SubtractRoundedHighNarrowingEven(In.Vi32(11), In.Vi32(18)));
        Check.Result(1744, "Sve2.SubtractRoundedHighNarrowingEven(Vector<int>, Vector<int>)", hash);
    }

    private static void M1745()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SubtractRoundedHighNarrowingEven(In.Vi64(0), In.Vi64(7)));
        hash = Hash.Add(hash, Sve2.SubtractRoundedHighNarrowingEven(In.Vi64(11), In.Vi64(18)));
        Check.Result(1745, "Sve2.SubtractRoundedHighNarrowingEven(Vector<long>, Vector<long>)", hash);
    }

    private static void M1746()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SubtractRoundedHighNarrowingEven(In.Vi16(0), In.Vi16(7)));
        hash = Hash.Add(hash, Sve2.SubtractRoundedHighNarrowingEven(In.Vi16(11), In.Vi16(18)));
        Check.Result(1746, "Sve2.SubtractRoundedHighNarrowingEven(Vector<short>, Vector<short>)", hash);
    }

    private static void M1747()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SubtractRoundedHighNarrowingEven(In.Vu32(0), In.Vu32(7)));
        hash = Hash.Add(hash, Sve2.SubtractRoundedHighNarrowingEven(In.Vu32(11), In.Vu32(18)));
        Check.Result(1747, "Sve2.SubtractRoundedHighNarrowingEven(Vector<uint>, Vector<uint>)", hash);
    }

    private static void M1748()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SubtractRoundedHighNarrowingEven(In.Vu64(0), In.Vu64(7)));
        hash = Hash.Add(hash, Sve2.SubtractRoundedHighNarrowingEven(In.Vu64(11), In.Vu64(18)));
        Check.Result(1748, "Sve2.SubtractRoundedHighNarrowingEven(Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M1749()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SubtractRoundedHighNarrowingEven(In.Vu16(0), In.Vu16(7)));
        hash = Hash.Add(hash, Sve2.SubtractRoundedHighNarrowingEven(In.Vu16(11), In.Vu16(18)));
        Check.Result(1749, "Sve2.SubtractRoundedHighNarrowingEven(Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M1750()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SubtractRoundedHighNarrowingOdd(In.Vu8(0), In.Vu16(7), In.Vu16(14)));
        hash = Hash.Add(hash, Sve2.SubtractRoundedHighNarrowingOdd(In.Vu8(11), In.Vu16(18), In.Vu16(25)));
        Check.Result(1750, "Sve2.SubtractRoundedHighNarrowingOdd(Vector<byte>, Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M1751()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SubtractRoundedHighNarrowingOdd(In.Vi32(0), In.Vi64(7), In.Vi64(14)));
        hash = Hash.Add(hash, Sve2.SubtractRoundedHighNarrowingOdd(In.Vi32(11), In.Vi64(18), In.Vi64(25)));
        Check.Result(1751, "Sve2.SubtractRoundedHighNarrowingOdd(Vector<int>, Vector<long>, Vector<long>)", hash);
    }

    private static void M1752()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SubtractRoundedHighNarrowingOdd(In.Vi8(0), In.Vi16(7), In.Vi16(14)));
        hash = Hash.Add(hash, Sve2.SubtractRoundedHighNarrowingOdd(In.Vi8(11), In.Vi16(18), In.Vi16(25)));
        Check.Result(1752, "Sve2.SubtractRoundedHighNarrowingOdd(Vector<sbyte>, Vector<short>, Vector<short>)", hash);
    }

    private static void M1753()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SubtractRoundedHighNarrowingOdd(In.Vi16(0), In.Vi32(7), In.Vi32(14)));
        hash = Hash.Add(hash, Sve2.SubtractRoundedHighNarrowingOdd(In.Vi16(11), In.Vi32(18), In.Vi32(25)));
        Check.Result(1753, "Sve2.SubtractRoundedHighNarrowingOdd(Vector<short>, Vector<int>, Vector<int>)", hash);
    }

    private static void M1754()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SubtractRoundedHighNarrowingOdd(In.Vu32(0), In.Vu64(7), In.Vu64(14)));
        hash = Hash.Add(hash, Sve2.SubtractRoundedHighNarrowingOdd(In.Vu32(11), In.Vu64(18), In.Vu64(25)));
        Check.Result(1754, "Sve2.SubtractRoundedHighNarrowingOdd(Vector<uint>, Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M1755()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SubtractRoundedHighNarrowingOdd(In.Vu16(0), In.Vu32(7), In.Vu32(14)));
        hash = Hash.Add(hash, Sve2.SubtractRoundedHighNarrowingOdd(In.Vu16(11), In.Vu32(18), In.Vu32(25)));
        Check.Result(1755, "Sve2.SubtractRoundedHighNarrowingOdd(Vector<ushort>, Vector<uint>, Vector<uint>)", hash);
    }

    private static void M1756()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SubtractSaturate(In.Vu8(0), In.Vu8(7)));
        hash = Hash.Add(hash, Sve2.SubtractSaturate(In.Vu8(11), In.Vu8(18)));
        Check.Result(1756, "Sve2.SubtractSaturate(Vector<byte>, Vector<byte>)", hash);
    }

    private static void M1757()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SubtractSaturate(In.Vi32(0), In.Vi32(7)));
        hash = Hash.Add(hash, Sve2.SubtractSaturate(In.Vi32(11), In.Vi32(18)));
        Check.Result(1757, "Sve2.SubtractSaturate(Vector<int>, Vector<int>)", hash);
    }

    private static void M1758()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SubtractSaturate(In.Vi64(0), In.Vi64(7)));
        hash = Hash.Add(hash, Sve2.SubtractSaturate(In.Vi64(11), In.Vi64(18)));
        Check.Result(1758, "Sve2.SubtractSaturate(Vector<long>, Vector<long>)", hash);
    }

    private static void M1759()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SubtractSaturate(In.Vi8(0), In.Vi8(7)));
        hash = Hash.Add(hash, Sve2.SubtractSaturate(In.Vi8(11), In.Vi8(18)));
        Check.Result(1759, "Sve2.SubtractSaturate(Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M1760()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SubtractSaturate(In.Vi16(0), In.Vi16(7)));
        hash = Hash.Add(hash, Sve2.SubtractSaturate(In.Vi16(11), In.Vi16(18)));
        Check.Result(1760, "Sve2.SubtractSaturate(Vector<short>, Vector<short>)", hash);
    }

    private static void M1761()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SubtractSaturate(In.Vu32(0), In.Vu32(7)));
        hash = Hash.Add(hash, Sve2.SubtractSaturate(In.Vu32(11), In.Vu32(18)));
        Check.Result(1761, "Sve2.SubtractSaturate(Vector<uint>, Vector<uint>)", hash);
    }

    private static void M1762()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SubtractSaturate(In.Vu64(0), In.Vu64(7)));
        hash = Hash.Add(hash, Sve2.SubtractSaturate(In.Vu64(11), In.Vu64(18)));
        Check.Result(1762, "Sve2.SubtractSaturate(Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M1763()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SubtractSaturate(In.Vu16(0), In.Vu16(7)));
        hash = Hash.Add(hash, Sve2.SubtractSaturate(In.Vu16(11), In.Vu16(18)));
        Check.Result(1763, "Sve2.SubtractSaturate(Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M1764()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SubtractWideningEven(In.Vu8(0), In.Vu8(7)));
        hash = Hash.Add(hash, Sve2.SubtractWideningEven(In.Vu8(11), In.Vu8(18)));
        Check.Result(1764, "Sve2.SubtractWideningEven(Vector<byte>, Vector<byte>)", hash);
    }

    private static void M1765()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SubtractWideningEven(In.Vi32(0), In.Vi32(7)));
        hash = Hash.Add(hash, Sve2.SubtractWideningEven(In.Vi32(11), In.Vi32(18)));
        Check.Result(1765, "Sve2.SubtractWideningEven(Vector<int>, Vector<int>)", hash);
    }

    private static void M1766()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SubtractWideningEven(In.Vi32(0), In.Vi16(7)));
        hash = Hash.Add(hash, Sve2.SubtractWideningEven(In.Vi32(11), In.Vi16(18)));
        Check.Result(1766, "Sve2.SubtractWideningEven(Vector<int>, Vector<short>)", hash);
    }

    private static void M1767()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SubtractWideningEven(In.Vi64(0), In.Vi32(7)));
        hash = Hash.Add(hash, Sve2.SubtractWideningEven(In.Vi64(11), In.Vi32(18)));
        Check.Result(1767, "Sve2.SubtractWideningEven(Vector<long>, Vector<int>)", hash);
    }

    private static void M1768()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SubtractWideningEven(In.Vi8(0), In.Vi8(7)));
        hash = Hash.Add(hash, Sve2.SubtractWideningEven(In.Vi8(11), In.Vi8(18)));
        Check.Result(1768, "Sve2.SubtractWideningEven(Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M1769()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SubtractWideningEven(In.Vi16(0), In.Vi8(7)));
        hash = Hash.Add(hash, Sve2.SubtractWideningEven(In.Vi16(11), In.Vi8(18)));
        Check.Result(1769, "Sve2.SubtractWideningEven(Vector<short>, Vector<sbyte>)", hash);
    }

    private static void M1770()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SubtractWideningEven(In.Vi16(0), In.Vi16(7)));
        hash = Hash.Add(hash, Sve2.SubtractWideningEven(In.Vi16(11), In.Vi16(18)));
        Check.Result(1770, "Sve2.SubtractWideningEven(Vector<short>, Vector<short>)", hash);
    }

    private static void M1771()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SubtractWideningEven(In.Vu32(0), In.Vu32(7)));
        hash = Hash.Add(hash, Sve2.SubtractWideningEven(In.Vu32(11), In.Vu32(18)));
        Check.Result(1771, "Sve2.SubtractWideningEven(Vector<uint>, Vector<uint>)", hash);
    }

    private static void M1772()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SubtractWideningEven(In.Vu32(0), In.Vu16(7)));
        hash = Hash.Add(hash, Sve2.SubtractWideningEven(In.Vu32(11), In.Vu16(18)));
        Check.Result(1772, "Sve2.SubtractWideningEven(Vector<uint>, Vector<ushort>)", hash);
    }

    private static void M1773()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SubtractWideningEven(In.Vu64(0), In.Vu32(7)));
        hash = Hash.Add(hash, Sve2.SubtractWideningEven(In.Vu64(11), In.Vu32(18)));
        Check.Result(1773, "Sve2.SubtractWideningEven(Vector<ulong>, Vector<uint>)", hash);
    }

    private static void M1774()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SubtractWideningEven(In.Vu16(0), In.Vu8(7)));
        hash = Hash.Add(hash, Sve2.SubtractWideningEven(In.Vu16(11), In.Vu8(18)));
        Check.Result(1774, "Sve2.SubtractWideningEven(Vector<ushort>, Vector<byte>)", hash);
    }

    private static void M1775()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SubtractWideningEven(In.Vu16(0), In.Vu16(7)));
        hash = Hash.Add(hash, Sve2.SubtractWideningEven(In.Vu16(11), In.Vu16(18)));
        Check.Result(1775, "Sve2.SubtractWideningEven(Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M1776()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SubtractWideningEvenOdd(In.Vi32(0), In.Vi32(7)));
        hash = Hash.Add(hash, Sve2.SubtractWideningEvenOdd(In.Vi32(11), In.Vi32(18)));
        Check.Result(1776, "Sve2.SubtractWideningEvenOdd(Vector<int>, Vector<int>)", hash);
    }

    private static void M1777()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SubtractWideningEvenOdd(In.Vi8(0), In.Vi8(7)));
        hash = Hash.Add(hash, Sve2.SubtractWideningEvenOdd(In.Vi8(11), In.Vi8(18)));
        Check.Result(1777, "Sve2.SubtractWideningEvenOdd(Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M1778()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SubtractWideningEvenOdd(In.Vi16(0), In.Vi16(7)));
        hash = Hash.Add(hash, Sve2.SubtractWideningEvenOdd(In.Vi16(11), In.Vi16(18)));
        Check.Result(1778, "Sve2.SubtractWideningEvenOdd(Vector<short>, Vector<short>)", hash);
    }

    private static void M1779()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SubtractWideningOdd(In.Vu8(0), In.Vu8(7)));
        hash = Hash.Add(hash, Sve2.SubtractWideningOdd(In.Vu8(11), In.Vu8(18)));
        Check.Result(1779, "Sve2.SubtractWideningOdd(Vector<byte>, Vector<byte>)", hash);
    }

    private static void M1780()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SubtractWideningOdd(In.Vi32(0), In.Vi32(7)));
        hash = Hash.Add(hash, Sve2.SubtractWideningOdd(In.Vi32(11), In.Vi32(18)));
        Check.Result(1780, "Sve2.SubtractWideningOdd(Vector<int>, Vector<int>)", hash);
    }

    private static void M1781()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SubtractWideningOdd(In.Vi32(0), In.Vi16(7)));
        hash = Hash.Add(hash, Sve2.SubtractWideningOdd(In.Vi32(11), In.Vi16(18)));
        Check.Result(1781, "Sve2.SubtractWideningOdd(Vector<int>, Vector<short>)", hash);
    }

    private static void M1782()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SubtractWideningOdd(In.Vi64(0), In.Vi32(7)));
        hash = Hash.Add(hash, Sve2.SubtractWideningOdd(In.Vi64(11), In.Vi32(18)));
        Check.Result(1782, "Sve2.SubtractWideningOdd(Vector<long>, Vector<int>)", hash);
    }

    private static void M1783()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SubtractWideningOdd(In.Vi8(0), In.Vi8(7)));
        hash = Hash.Add(hash, Sve2.SubtractWideningOdd(In.Vi8(11), In.Vi8(18)));
        Check.Result(1783, "Sve2.SubtractWideningOdd(Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M1784()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SubtractWideningOdd(In.Vi16(0), In.Vi8(7)));
        hash = Hash.Add(hash, Sve2.SubtractWideningOdd(In.Vi16(11), In.Vi8(18)));
        Check.Result(1784, "Sve2.SubtractWideningOdd(Vector<short>, Vector<sbyte>)", hash);
    }

    private static void M1785()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SubtractWideningOdd(In.Vi16(0), In.Vi16(7)));
        hash = Hash.Add(hash, Sve2.SubtractWideningOdd(In.Vi16(11), In.Vi16(18)));
        Check.Result(1785, "Sve2.SubtractWideningOdd(Vector<short>, Vector<short>)", hash);
    }

    private static void M1786()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SubtractWideningOdd(In.Vu32(0), In.Vu32(7)));
        hash = Hash.Add(hash, Sve2.SubtractWideningOdd(In.Vu32(11), In.Vu32(18)));
        Check.Result(1786, "Sve2.SubtractWideningOdd(Vector<uint>, Vector<uint>)", hash);
    }

    private static void M1787()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SubtractWideningOdd(In.Vu32(0), In.Vu16(7)));
        hash = Hash.Add(hash, Sve2.SubtractWideningOdd(In.Vu32(11), In.Vu16(18)));
        Check.Result(1787, "Sve2.SubtractWideningOdd(Vector<uint>, Vector<ushort>)", hash);
    }

    private static void M1788()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SubtractWideningOdd(In.Vu64(0), In.Vu32(7)));
        hash = Hash.Add(hash, Sve2.SubtractWideningOdd(In.Vu64(11), In.Vu32(18)));
        Check.Result(1788, "Sve2.SubtractWideningOdd(Vector<ulong>, Vector<uint>)", hash);
    }

    private static void M1789()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SubtractWideningOdd(In.Vu16(0), In.Vu8(7)));
        hash = Hash.Add(hash, Sve2.SubtractWideningOdd(In.Vu16(11), In.Vu8(18)));
        Check.Result(1789, "Sve2.SubtractWideningOdd(Vector<ushort>, Vector<byte>)", hash);
    }

    private static void M1790()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SubtractWideningOdd(In.Vu16(0), In.Vu16(7)));
        hash = Hash.Add(hash, Sve2.SubtractWideningOdd(In.Vu16(11), In.Vu16(18)));
        Check.Result(1790, "Sve2.SubtractWideningOdd(Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M1791()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SubtractWideningOddEven(In.Vi32(0), In.Vi32(7)));
        hash = Hash.Add(hash, Sve2.SubtractWideningOddEven(In.Vi32(11), In.Vi32(18)));
        Check.Result(1791, "Sve2.SubtractWideningOddEven(Vector<int>, Vector<int>)", hash);
    }

    private static void M1792()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SubtractWideningOddEven(In.Vi8(0), In.Vi8(7)));
        hash = Hash.Add(hash, Sve2.SubtractWideningOddEven(In.Vi8(11), In.Vi8(18)));
        Check.Result(1792, "Sve2.SubtractWideningOddEven(Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M1793()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.SubtractWideningOddEven(In.Vi16(0), In.Vi16(7)));
        hash = Hash.Add(hash, Sve2.SubtractWideningOddEven(In.Vi16(11), In.Vi16(18)));
        Check.Result(1793, "Sve2.SubtractWideningOddEven(Vector<short>, Vector<short>)", hash);
    }

    private static void M1794()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.VectorTableLookup((In.Vu8(0), In.Vu8(7)), In.Countu8(1)));
        hash = Hash.Add(hash, Sve2.VectorTableLookup((In.Vu8(11), In.Vu8(18)), In.Countu8(17)));
        Check.Result(1794, "Sve2.VectorTableLookup((Vector<byte>, Vector<byte>), Vector<byte>)", hash);
    }

    private static void M1795()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.VectorTableLookup((In.Vf64(0), In.Vf64(7)), In.Countu64(1)));
        hash = Hash.Add(hash, Sve2.VectorTableLookup((In.Vf64(11), In.Vf64(18)), In.Countu64(17)));
        Check.Result(1795, "Sve2.VectorTableLookup((Vector<double>, Vector<double>), Vector<ulong>)", hash);
    }

    private static void M1796()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.VectorTableLookup((In.Vf32(0), In.Vf32(7)), In.Countu32(1)));
        hash = Hash.Add(hash, Sve2.VectorTableLookup((In.Vf32(11), In.Vf32(18)), In.Countu32(17)));
        Check.Result(1796, "Sve2.VectorTableLookup((Vector<float>, Vector<float>), Vector<uint>)", hash);
    }

    private static void M1797()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.VectorTableLookup((In.Vi32(0), In.Vi32(7)), In.Countu32(1)));
        hash = Hash.Add(hash, Sve2.VectorTableLookup((In.Vi32(11), In.Vi32(18)), In.Countu32(17)));
        Check.Result(1797, "Sve2.VectorTableLookup((Vector<int>, Vector<int>), Vector<uint>)", hash);
    }

    private static void M1798()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.VectorTableLookup((In.Vi64(0), In.Vi64(7)), In.Countu64(1)));
        hash = Hash.Add(hash, Sve2.VectorTableLookup((In.Vi64(11), In.Vi64(18)), In.Countu64(17)));
        Check.Result(1798, "Sve2.VectorTableLookup((Vector<long>, Vector<long>), Vector<ulong>)", hash);
    }

    private static void M1799()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.VectorTableLookup((In.Vi8(0), In.Vi8(7)), In.Countu8(1)));
        hash = Hash.Add(hash, Sve2.VectorTableLookup((In.Vi8(11), In.Vi8(18)), In.Countu8(17)));
        Check.Result(1799, "Sve2.VectorTableLookup((Vector<sbyte>, Vector<sbyte>), Vector<byte>)", hash);
    }

    private static void M1800()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.VectorTableLookup((In.Vi16(0), In.Vi16(7)), In.Countu16(1)));
        hash = Hash.Add(hash, Sve2.VectorTableLookup((In.Vi16(11), In.Vi16(18)), In.Countu16(17)));
        Check.Result(1800, "Sve2.VectorTableLookup((Vector<short>, Vector<short>), Vector<ushort>)", hash);
    }

    private static void M1801()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.VectorTableLookup((In.Vu32(0), In.Vu32(7)), In.Countu32(1)));
        hash = Hash.Add(hash, Sve2.VectorTableLookup((In.Vu32(11), In.Vu32(18)), In.Countu32(17)));
        Check.Result(1801, "Sve2.VectorTableLookup((Vector<uint>, Vector<uint>), Vector<uint>)", hash);
    }

    private static void M1802()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.VectorTableLookup((In.Vu64(0), In.Vu64(7)), In.Countu64(1)));
        hash = Hash.Add(hash, Sve2.VectorTableLookup((In.Vu64(11), In.Vu64(18)), In.Countu64(17)));
        Check.Result(1802, "Sve2.VectorTableLookup((Vector<ulong>, Vector<ulong>), Vector<ulong>)", hash);
    }

    private static void M1803()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.VectorTableLookup((In.Vu16(0), In.Vu16(7)), In.Countu16(1)));
        hash = Hash.Add(hash, Sve2.VectorTableLookup((In.Vu16(11), In.Vu16(18)), In.Countu16(17)));
        Check.Result(1803, "Sve2.VectorTableLookup((Vector<ushort>, Vector<ushort>), Vector<ushort>)", hash);
    }

    private static void M1804()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.VectorTableLookupExtension(In.Vu8(0), In.Vu8(7), In.Countu8(2)));
        hash = Hash.Add(hash, Sve2.VectorTableLookupExtension(In.Vu8(11), In.Vu8(18), In.Countu8(18)));
        Check.Result(1804, "Sve2.VectorTableLookupExtension(Vector<byte>, Vector<byte>, Vector<byte>)", hash);
    }

    private static void M1805()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.VectorTableLookupExtension(In.Vf64(0), In.Vf64(7), In.Countu64(2)));
        hash = Hash.Add(hash, Sve2.VectorTableLookupExtension(In.Vf64(11), In.Vf64(18), In.Countu64(18)));
        Check.Result(1805, "Sve2.VectorTableLookupExtension(Vector<double>, Vector<double>, Vector<ulong>)", hash);
    }

    private static void M1806()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.VectorTableLookupExtension(In.Vf32(0), In.Vf32(7), In.Countu32(2)));
        hash = Hash.Add(hash, Sve2.VectorTableLookupExtension(In.Vf32(11), In.Vf32(18), In.Countu32(18)));
        Check.Result(1806, "Sve2.VectorTableLookupExtension(Vector<float>, Vector<float>, Vector<uint>)", hash);
    }

    private static void M1807()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.VectorTableLookupExtension(In.Vi32(0), In.Vi32(7), In.Countu32(2)));
        hash = Hash.Add(hash, Sve2.VectorTableLookupExtension(In.Vi32(11), In.Vi32(18), In.Countu32(18)));
        Check.Result(1807, "Sve2.VectorTableLookupExtension(Vector<int>, Vector<int>, Vector<uint>)", hash);
    }

    private static void M1808()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.VectorTableLookupExtension(In.Vi64(0), In.Vi64(7), In.Countu64(2)));
        hash = Hash.Add(hash, Sve2.VectorTableLookupExtension(In.Vi64(11), In.Vi64(18), In.Countu64(18)));
        Check.Result(1808, "Sve2.VectorTableLookupExtension(Vector<long>, Vector<long>, Vector<ulong>)", hash);
    }

    private static void M1809()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.VectorTableLookupExtension(In.Vi8(0), In.Vi8(7), In.Countu8(2)));
        hash = Hash.Add(hash, Sve2.VectorTableLookupExtension(In.Vi8(11), In.Vi8(18), In.Countu8(18)));
        Check.Result(1809, "Sve2.VectorTableLookupExtension(Vector<sbyte>, Vector<sbyte>, Vector<byte>)", hash);
    }

    private static void M1810()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.VectorTableLookupExtension(In.Vi16(0), In.Vi16(7), In.Countu16(2)));
        hash = Hash.Add(hash, Sve2.VectorTableLookupExtension(In.Vi16(11), In.Vi16(18), In.Countu16(18)));
        Check.Result(1810, "Sve2.VectorTableLookupExtension(Vector<short>, Vector<short>, Vector<ushort>)", hash);
    }

    private static void M1811()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.VectorTableLookupExtension(In.Vu32(0), In.Vu32(7), In.Countu32(2)));
        hash = Hash.Add(hash, Sve2.VectorTableLookupExtension(In.Vu32(11), In.Vu32(18), In.Countu32(18)));
        Check.Result(1811, "Sve2.VectorTableLookupExtension(Vector<uint>, Vector<uint>, Vector<uint>)", hash);
    }

    private static void M1812()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.VectorTableLookupExtension(In.Vu64(0), In.Vu64(7), In.Countu64(2)));
        hash = Hash.Add(hash, Sve2.VectorTableLookupExtension(In.Vu64(11), In.Vu64(18), In.Countu64(18)));
        Check.Result(1812, "Sve2.VectorTableLookupExtension(Vector<ulong>, Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M1813()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.VectorTableLookupExtension(In.Vu16(0), In.Vu16(7), In.Countu16(2)));
        hash = Hash.Add(hash, Sve2.VectorTableLookupExtension(In.Vu16(11), In.Vu16(18), In.Countu16(18)));
        Check.Result(1813, "Sve2.VectorTableLookupExtension(Vector<ushort>, Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M1814()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.Xor(In.Vu8(0), In.Vu8(7), In.Vu8(14)));
        hash = Hash.Add(hash, Sve2.Xor(In.Vu8(11), In.Vu8(18), In.Vu8(25)));
        Check.Result(1814, "Sve2.Xor(Vector<byte>, Vector<byte>, Vector<byte>)", hash);
    }

    private static void M1815()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.Xor(In.Vi32(0), In.Vi32(7), In.Vi32(14)));
        hash = Hash.Add(hash, Sve2.Xor(In.Vi32(11), In.Vi32(18), In.Vi32(25)));
        Check.Result(1815, "Sve2.Xor(Vector<int>, Vector<int>, Vector<int>)", hash);
    }

    private static void M1816()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.Xor(In.Vi64(0), In.Vi64(7), In.Vi64(14)));
        hash = Hash.Add(hash, Sve2.Xor(In.Vi64(11), In.Vi64(18), In.Vi64(25)));
        Check.Result(1816, "Sve2.Xor(Vector<long>, Vector<long>, Vector<long>)", hash);
    }

    private static void M1817()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.Xor(In.Vi8(0), In.Vi8(7), In.Vi8(14)));
        hash = Hash.Add(hash, Sve2.Xor(In.Vi8(11), In.Vi8(18), In.Vi8(25)));
        Check.Result(1817, "Sve2.Xor(Vector<sbyte>, Vector<sbyte>, Vector<sbyte>)", hash);
    }

    private static void M1818()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.Xor(In.Vi16(0), In.Vi16(7), In.Vi16(14)));
        hash = Hash.Add(hash, Sve2.Xor(In.Vi16(11), In.Vi16(18), In.Vi16(25)));
        Check.Result(1818, "Sve2.Xor(Vector<short>, Vector<short>, Vector<short>)", hash);
    }

    private static void M1819()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.Xor(In.Vu32(0), In.Vu32(7), In.Vu32(14)));
        hash = Hash.Add(hash, Sve2.Xor(In.Vu32(11), In.Vu32(18), In.Vu32(25)));
        Check.Result(1819, "Sve2.Xor(Vector<uint>, Vector<uint>, Vector<uint>)", hash);
    }

    private static void M1820()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.Xor(In.Vu64(0), In.Vu64(7), In.Vu64(14)));
        hash = Hash.Add(hash, Sve2.Xor(In.Vu64(11), In.Vu64(18), In.Vu64(25)));
        Check.Result(1820, "Sve2.Xor(Vector<ulong>, Vector<ulong>, Vector<ulong>)", hash);
    }

    private static void M1821()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.Xor(In.Vu16(0), In.Vu16(7), In.Vu16(14)));
        hash = Hash.Add(hash, Sve2.Xor(In.Vu16(11), In.Vu16(18), In.Vu16(25)));
        Check.Result(1821, "Sve2.Xor(Vector<ushort>, Vector<ushort>, Vector<ushort>)", hash);
    }

    private static void M1822()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.XorRotateRight(In.Vu8(0), In.Vu8(7), 5));
        hash = Hash.Add(hash, Sve2.XorRotateRight(In.Vu8(11), In.Vu8(18), 2));
        Check.Result(1822, "Sve2.XorRotateRight(Vector<byte>, Vector<byte>, byte)", hash);
    }

    private static void M1823()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.XorRotateRight(In.Vi32(0), In.Vi32(7), 22));
        hash = Hash.Add(hash, Sve2.XorRotateRight(In.Vi32(11), In.Vi32(18), 2));
        Check.Result(1823, "Sve2.XorRotateRight(Vector<int>, Vector<int>, byte)", hash);
    }

    private static void M1824()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.XorRotateRight(In.Vi64(0), In.Vi64(7), 45));
        hash = Hash.Add(hash, Sve2.XorRotateRight(In.Vi64(11), In.Vi64(18), 2));
        Check.Result(1824, "Sve2.XorRotateRight(Vector<long>, Vector<long>, byte)", hash);
    }

    private static void M1825()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.XorRotateRight(In.Vi8(0), In.Vi8(7), 5));
        hash = Hash.Add(hash, Sve2.XorRotateRight(In.Vi8(11), In.Vi8(18), 2));
        Check.Result(1825, "Sve2.XorRotateRight(Vector<sbyte>, Vector<sbyte>, byte)", hash);
    }

    private static void M1826()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.XorRotateRight(In.Vi16(0), In.Vi16(7), 11));
        hash = Hash.Add(hash, Sve2.XorRotateRight(In.Vi16(11), In.Vi16(18), 2));
        Check.Result(1826, "Sve2.XorRotateRight(Vector<short>, Vector<short>, byte)", hash);
    }

    private static void M1827()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.XorRotateRight(In.Vu32(0), In.Vu32(7), 22));
        hash = Hash.Add(hash, Sve2.XorRotateRight(In.Vu32(11), In.Vu32(18), 2));
        Check.Result(1827, "Sve2.XorRotateRight(Vector<uint>, Vector<uint>, byte)", hash);
    }

    private static void M1828()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.XorRotateRight(In.Vu64(0), In.Vu64(7), 45));
        hash = Hash.Add(hash, Sve2.XorRotateRight(In.Vu64(11), In.Vu64(18), 2));
        Check.Result(1828, "Sve2.XorRotateRight(Vector<ulong>, Vector<ulong>, byte)", hash);
    }

    private static void M1829()
    {
        ulong hash = Hash.Start;
        hash = Hash.Add(hash, Sve2.XorRotateRight(In.Vu16(0), In.Vu16(7), 11));
        hash = Hash.Add(hash, Sve2.XorRotateRight(In.Vu16(11), In.Vu16(18), 2));
        Check.Result(1829, "Sve2.XorRotateRight(Vector<ushort>, Vector<ushort>, byte)", hash);
    }
}
