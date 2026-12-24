/// Test summary
/// </summary>
/// <param name="firstNumber">Any number</param>
/// <returns>List of students</returns>
/// 




//public List<Student> Pagination()
//{
//	return [.. students.OrderByDescending(s => s.GPA)
//					   .Skip(1)
//					   .Take(2)];
//}



// <summary>
/// Query 8 - Safe Single Item Lookup - FirstOrDefault
/// Goal: Find the first student in the "CIVIL" department without crashing if none exists.
/// </summary>
/// <returns>List of student</returns>
//public Student? SafeSingleTimeRetrival()
//{
//	// Returns null instead of throwing InvalidOperationException (unlike .First())
//	return students.FirstOrDefault<Student>(
//		s => s.Department == "CIVIL");
//}





/// Query 10 - Checking Conditions (Any and All)
/// Goal: Check if any student failed (GPA < 7.0) and whether all students are adults.
/// </summary>
/// <returns>Tuple values</returns>
/// 

//public (bool hasLowGpa, bool isAllAreAdults) CheckingConditions()
//{
//	bool hasLowGpa = students.Any(s => s.GPA < 7.0);        // true
//	bool isAllAreAdults = students.All(s => s.Age >= 18);   // true

//	return (hasLowGpa, isAllAreAdults);
//}