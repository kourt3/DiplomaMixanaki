Module Module1
    Public Class Erwthsh
        Public id As Integer
        Public NumQuest As Integer
        Public Question As String
        Public Apanthseis As New List(Of Apanthsh)
        Sub Options(Str As String, Optional Correct As Boolean = False)
            Apanthseis.Add(New Apanthsh With {.Apanthsh = Str, .Correct = Correct})
        End Sub
        Public Class Apanthsh
            Dim id As Integer
            Public Apanthsh As String
            Public Correct As Boolean
        End Class
    End Class
    Sub Main()
        Console.OutputEncoding = System.Text.Encoding.UTF8
        Dim Erwthsh(66) As Erwthsh
        Erwthsh(0) = New Erwthsh
        Erwthsh(0).NumQuest = 1
        Erwthsh(0).Question = "To καλοκαίρι οδηγείτε τη μοτοσυκλέτα με κοντό παντελόνι:"
        Erwthsh(0).Options("Όχι, γιατί με την παραμικρή πτώση θα έχετε σοβαρές σωματικές κακώσεις.", True)
        Erwthsh(0).Options("Ναι, αρκεί να φοράτε προστατευτικό κράνος.")
        Erwthsh(0).Options("Ναι, αλλά με προσοχή και μικρή ταχύτητα.")

        Erwthsh(1) = New Erwthsh
        Erwthsh(1).NumQuest = 2
        Erwthsh(1).Question = "Τι πρέπει να προσέξει ιδιαίτερα ο δικυκλιστής προκειμένου να αγοράσει προστατευτικό κράνος:"
        Erwthsh(1).Options("Το κράνος να διατίθεται στην αγορά ανεξάρτητα αν είναι ή όχι εγκεκριμένου τύπου.")
        Erwthsh(1).Options("Το κράνος να είναι έγχρωμο.")
        Erwthsh(1).Options("Το κράνος να είναι εγκεκριμένου τύπου και να ταιριάζει στο κεφάλι του δικυκλιστή που θα το χρησιμοποιήσει.", True)

        Erwthsh(2) = New Erwthsh
        Erwthsh(2).NumQuest = 3
        Erwthsh(2).Question = "Μία δίκυκλη μοτοσυκλέτα που έχει κινητήρα 75 cc κινείται στο επαρχιακό οδικό δίκτυο. Ποιο είναι το μέγιστο επιτρεπόμενο όριο ταχύτητας με το οποίο μπορεί να κινείται:"
        Erwthsh(2).Options("80 km/h.")
        Erwthsh(2).Options("100 km/h.")
        Erwthsh(2).Options("70 km/h.", True)

        Erwthsh(3) = New Erwthsh
        Erwthsh(3).NumQuest = 4
        Erwthsh(3).Question = "Γιατί ο δικυκλιστής, ακόμα και την ημέρα, πρέπει να οδηγεί με τα φώτα αναμμένα:"
        Erwthsh(3).Options("Για να είναι καλύτερα ορατός.", True)
        Erwthsh(3).Options("Για να βλέπει καλύτερα τα οχήματα που ακολουθεί.")
        Erwthsh(3).Options("Για να βλέπει καλύτερα τα αντιθέτως ερχόμενα οχήματα.")

        Erwthsh(4) = New Erwthsh
        Erwthsh(4).NumQuest = 5
        Erwthsh(4).Question = "Μια δίκυκλη μοτοσυκλέτα που έχει κινητήρα 120 cc, κινείται σε οδό ταχείας κυκλοφορίας. Ποιο είναι το μέγιστο επιτρεπόμενο όριο ταχύτητας με το οποίο μπορεί να κινείται:"
        Erwthsh(4).Options("110 km/h.")
        Erwthsh(4).Options("80 km/h.", True)
        Erwthsh(4).Options("90 km/h.")

        Erwthsh(5) = New Erwthsh
        Erwthsh(5).NumQuest = 6
        Erwthsh(5).Question = "Η αλυσίδα που μεταδίδει την κίνηση από τον κινητήρα στον τροχό της μοτοσυκλέτας, πόση κάθετη ανοχή (να παίζει ελεύθερα πάνω - κάτω) πρέπει να έχει, αν εξεταστεί στη μέση της αποστάσεως κινητήρα - τροχού:"
        Erwthsh(5).Options("2-3 cm.", True)
        Erwthsh(5).Options("Πρέπει να είναι σφιγμένη τελείως.")
        Erwthsh(5).Options("4-5 cm.")

        Erwthsh(6) = New Erwthsh
        Erwthsh(6).NumQuest = 7
        Erwthsh(6).Question = "Σε ένα ιδανικό φρενάρισμα, τι ποσοστό συμμετοχής έχει το φρένο κάθε τροχού της μοτοσυκλέτας:"
        Erwthsh(6).Options("50% ο εμπρόσθιος και 50% ο οπίσθιος.")
        Erwthsh(6).Options("75% ο εμπρόσθιος και 25% ο οπίσθιος.", True)
        Erwthsh(6).Options("25% ο εμπρόσθιος και 75% ο οπίσθιος.")


        Erwthsh(7) = New Erwthsh
        Erwthsh(7).NumQuest = 8
        Erwthsh(7).Question = "Όταν βρέχει και οδηγείτε μοτοσυκλέτα, σε πόση απόσταση ακολουθείτε ένα προπορευόμενο όχημα:"
        Erwthsh(7).Options("Σε κάποια απόσταση που κρίνετε ασφαλή.")
        Erwthsh(7).Options("Διπλάσια περίπου απ' ό,τι σε στεγνό δρόμο.", True)
        Erwthsh(7).Options("Όση κρατάτε και σε στεγνό δρόμο.")


        Erwthsh(8) = New Erwthsh
        Erwthsh(8).NumQuest = 9
        Erwthsh(8).Question = "Αν στο δρόμο που οδηγείτε το δίκυκλο, υπάρχει ένα τμήμα με πρόσφατη ασφαλτόστρωση τι κάνετε:"
        Erwthsh(8).Options("Το ακολουθείτε γιατί έχει καλύτερο βαθμό προσφύσεως.", True)
        Erwthsh(8).Options("Το αποφεύγετε.")
        Erwthsh(8).Options("Το αγνοείτε.")


        Erwthsh(9) = New Erwthsh
        Erwthsh(9).NumQuest = 10
        Erwthsh(9).Question = "Ποιον τύπο αναφλεκτήρα (μπουζί) χρησιμοποιείτε στη μοτοσυκλέτα σας:"
        Erwthsh(9).Options("Ίδιο τύπο με αυτόν που συνιστά ένας φίλος σας δικυκλιστής.")
        Erwthsh(9).Options("Ίδιο ή αντίστοιχο τύπο με αυτόν που καθορίζει ο κατασκευαστής.", True)
        Erwthsh(9).Options("Οποιονδήποτε τύπο, αρκεί να μπορεί να βιδωθεί σωστά.")

        Erwthsh(10) = New Erwthsh
        Erwthsh(10).NumQuest = 11
        Erwthsh(10).Question = "Οδηγώντας τη μοτοσυκλέτα σας, βρίσκεσθε πίσω από ένα φορτηγό αυτοκίνητο, τι κάνετε:"
        Erwthsh(10).Options("Ακολουθείτε ακριβώς από πίσω του.")
        Erwthsh(10).Options("Το προσπερνάτε ώστε να έχετε οπωσδήποτε ορατότητα.")
        Erwthsh(10).Options("Το προσπερνάτε ή μένετε σε αρκετή απόσταση πίσω του ώστε να έχετε ορατότητα.", True)

        Erwthsh(11) = New Erwthsh
        Erwthsh(11).NumQuest = 12
        Erwthsh(11).Question = "Πόσο σφικτό πρέπει να είναι το κράνος του δικυκλιστή στο κεφάλι του:"
        Erwthsh(11).Options("Να εφαρμόζει χωρίς να σφίγγει το κεφάλι.", True)
        Erwthsh(11).Options("Πολύ χαλαρό για να μην ιδρώνει το κεφάλι.")
        Erwthsh(11).Options("Ιδιαίτερα σφικτό, ώστε να μη βγαίνει σε περίπτωση συγκρούσεως.")


        Erwthsh(12) = New Erwthsh
        Erwthsh(12).NumQuest = 13
        Erwthsh(12).Question = "Ξαφνικά, ενώ οδηγείτε το δίκυκλό σας, εμφανίζεται στο δρόμο μία μπάλα. Τι θα κάνετε:"
        Erwthsh(12).Options("Κρατάτε σταθερή πορεία.")
        Erwthsh(12).Options("Φρενάρετε γιατί πιθανόν να την ακολουθεί κάποιο παιδί.", True)
        Erwthsh(12).Options("Προσπαθείτε να αποφύγετε την μπάλα.")


        Erwthsh(13) = New Erwthsh
        Erwthsh(13).NumQuest = 14
        Erwthsh(13).Question = "Μπορείτε να ρυμουλκείτε με το δίκυκλό σας:"
        Erwthsh(13).Options("Ένα ποδήλατο.")
        Erwthsh(13).Options("Ένα άλλο δίκυκλο.")
        Erwthsh(13).Options("Ούτε ποδήλατο ούτε δίκυκλο.", True)

        Erwthsh(14) = New Erwthsh
        Erwthsh(14).NumQuest = 15
        Erwthsh(14).Question = "Ποια από τα παρακάτω εξαρτήματα δεν αποτελούν εξοπλισμό του δικυκλιστή:"
        Erwthsh(14).Options("Ζώνη μέσης και κράνος.")
        Erwthsh(14).Options("Μπότες και γάντια.")
        Erwthsh(14).Options("Επιταχυντήρας και διακόπτης φώτων.", True)

        Erwthsh(15) = New Erwthsh
        Erwthsh(15).NumQuest = 16
        Erwthsh(15).Question = "Μια δίκυκλη μοτοσυκλέτα με κινητήρα 200 cc κινείται σε επαρχιακό οδικό δίκτυο. Ποιο είναι το μέγιστο επιτρεπόμενο όριο ταχύτητας με το οποίο μπορεί να κινείται:"
        Erwthsh(15).Options("70 km/h.")
        Erwthsh(15).Options("90 km/h", True)
        Erwthsh(15).Options("100 km/h.")

        Erwthsh(16) = New Erwthsh
        Erwthsh(16).NumQuest = 17
        Erwthsh(16).Question = "Ξαφνικά, ενώ οδηγείτε το δίκυκλό σας, συναντάτε στο δρόμο σας μία μεγάλη κηλίδα λαδιού. Τι θα κάνετε:"
        Erwthsh(16).Options("Προσπαθείτε να την αποφύγετε με κάθε τρόπο.")
        Erwthsh(16).Options("Αναπτύσσετε ταχύτητα και περνάτε γρήγορα την κηλίδα.")
        Erwthsh(16).Options("Περνάτε με κλειστό γκάζι και σταθερό τιμόνι σε ευθεία πορεία.", True)

        Erwthsh(17) = New Erwthsh
        Erwthsh(17).NumQuest = 18
        Erwthsh(17).Question = "Όταν αυξάνοντας τις στροφές του κινητήρα του δικύκλου σας περνάτε στην κόκκινη περιοχή του στροφόμετρου, τότε τι συμβαίνει στην ιπποδύναμη του δικύκλου:"
        Erwthsh(17).Options("Μειώνεται.", True)
        Erwthsh(17).Options("Αυξάνεται.")
        Erwthsh(17).Options("Παραμένει σταθερή.")

        Erwthsh(18) = New Erwthsh
        Erwthsh(18).NumQuest = 19
        Erwthsh(18).Question = "Σε ποιο ύψος πρέπει να βρίσκονται οι μοχλοί φρένου και συμπλέκτη στο τιμόνι του δικύκλου:"
        Erwthsh(18).Options("Στο ύψος της ανοικτής παλάμης του οδηγού, όταν ακουμπάει στο τιμόνι.", True)
        Erwthsh(18).Options("Λίγο χαμηλότερα από το τιμόνι.")
        Erwthsh(18).Options("Λίγο ψηλότερα από το τιμόνι.")

        Erwthsh(19) = New Erwthsh
        Erwthsh(19).NumQuest = 20
        Erwthsh(19).Question = "Σε μία διασταύρωση έχετε προτεραιότητα οδηγώντας το δίκυκλό σας. Την διεκδικείτε επίμονα:"
        Erwthsh(19).Options("Όχι, γιατί το ατύχημα με δίκυκλο δεν έχει δυσάρεστες συνέπειες για τον αναβάτη του.")
        Erwthsh(19).Options("Όχι, γιατί αυτό είναι επικίνδυνο.", True)
        Erwthsh(19).Options("Ναι, γιατί αυτό είναι νόμιμο.")

        Erwthsh(20) = New Erwthsh
        Erwthsh(20).NumQuest = 21
        Erwthsh(20).Question = "Όταν ακολουθείτε, οδηγώντας τη μοτοσυκλέτα σας, ένα αυτοκίνητο, σε ποιες θέσεις αποφεύγετε να τοποθετείστε:"
        Erwthsh(20).Options("Ακριβώς πίσω από το αυτοκίνητο.")
        Erwthsh(20).Options("Αριστερά από το αυτοκίνητο.")
        Erwthsh(20).Options("Στις θέσεις εκείνες που δεν καλύπτονται από τους καθρέπτες του αυτοκινήτου.", True)

        Erwthsh(21) = New Erwthsh
        Erwthsh(21).NumQuest = 22
        Erwthsh(21).Question = "Ποιον τύπο λαδιού χρησιμοποιείτε για τον κινητήρα της μοτοσυκλέτας σας και κάθε πότε αλλάζετε λάδια:"
        Erwthsh(21).Options("Τον τύπο που ορίζει ο κατασκευαστής και αλλάζετε λάδια όταν αντιληφθείτε ότι ο κινητήρας υπερθερμαίνεται.")
        Erwthsh(21).Options("Τον τύπο που ορίζει ο κατασκευαστής και αλλάζετε κάθε 1000 km.")
        Erwthsh(21).Options("Τον τύπο που έχει τη ρευστότητα που ορίζει ο κατασκευαστής και αλλάζετε σε τακτά χρονικά διαστήματα, σύμφωνα με όσα καθορίζoυν οι κατασκευαστές των λαδιών και της μοτοσυκλέτας.", True)

        Erwthsh(22) = New Erwthsh
        Erwthsh(22).NumQuest = 23
        Erwthsh(22).Question = "Σε μία σύγκρουση μοτοσυκλέτας με αυτοκίνητο τι πιστεύετε ότι προστατεύει το δικυκλιστή:"
        Erwthsh(22).Options("Η μικρή μάζα της μοτοσυκλέτας.")
        Erwthsh(22).Options("Η εκτίναξή του από τη μοτοσυκλέτα.")
        Erwthsh(22).Options("Το κατάλληλο ντύσιμο και το σωστό προστατευτικό κράνος.", True)

        Erwthsh(23) = New Erwthsh
        Erwthsh(23).NumQuest = 24
        Erwthsh(23).Question = "Μια μοτοσυκλέτα που αναπτύσσει ταχύτητα πάνω από 40 km/h πρέπει να διαθέτει:"
        Erwthsh(23).Options("Μόνο φώτα διασταυρώσεως.")
        Erwthsh(23).Options("Δεν επιβάλλεται να έχει φώτα πορείας.")
        Erwthsh(23).Options("Μέχρι δύο φώτα πορείας, τοποθετημένα συμμετρικά το ένα κοντά στο άλλο.", True)

        Erwthsh(24) = New Erwthsh
        Erwthsh(24).NumQuest = 25
        Erwthsh(24).Question = "Το ανώτατο επιτρεπόμενο όριο ταχύτητας μιας δίκυκλης μοτοσυκλέτας με κινητήρα πάνω από 125 cc, όταν κινείται σε αυτοκινητόδρομο, είναι:"
        Erwthsh(24).Options("60 km/h.")
        Erwthsh(24).Options("130 km/h.", True)
        Erwthsh(24).Options("75 km/h.")

        Erwthsh(25) = New Erwthsh
        Erwthsh(25).NumQuest = 26
        Erwthsh(25).Question = "Πλησιάζετε οδηγώντας το δίκυκλό σας σε διασταύρωση, όπου ο φωτεινός σηματοδότης δείχνει κόκκινο φως. Στο οδόστρωμα μπροστά υπάρχει σημασμένη διάβαση πεζών. Πού θα σταματήσετε περιμένοντας ο σηματοδότης να δείξει πράσινο φως:"
        Erwthsh(25).Options("Μόλις περάσετε τη σημασμένη διάβαση των πεζών.")
        Erwthsh(25).Options("Πριν ακριβώς από τη σημασμένη διάβαση των πεζών.", True)
        Erwthsh(25).Options("Επάνω στη σημασμένη διάβαση των πεζών.")

        Erwthsh(26) = New Erwthsh
        Erwthsh(26).NumQuest = 27
        Erwthsh(26).Question = "Ο οδηγός μιας μοτοσυκλέτας υποχρεούται όταν οδηγεί:"
        Erwthsh(26).Options("Να κρατά το τιμόνι με τα δύο χέρια, εκτός αν δίνει σήμα σύμφωνα με τις διατάξεις του Κ.Ο.Κ.", True)
        Erwthsh(26).Options("Να κρατά το τιμόνι με το αριστερό χέρι.")
        Erwthsh(26).Options("Να κρατά το τιμόνι με το δεξί χέρι.")

        Erwthsh(27) = New Erwthsh
        Erwthsh(27).NumQuest = 28
        Erwthsh(27).Question = "Σε ποια σημεία γύρω από ένα φορτηγό ή λεωφορείο δεν διακρίνεται ένα δίκυκλο από τον οδηγό του φορτηγού ή του λεωφορείου:"
        Erwthsh(27).Options("Δεξιά και από το μέσο του μήκους του και πίσω.")
        Erwthsh(27).Options("Ακριβώς από πίσω του.", True)
        Erwthsh(27).Options("Αριστερά και από το μέσο του μήκους του και πίσω.")

        Erwthsh(28) = New Erwthsh
        Erwthsh(28).NumQuest = 29
        Erwthsh(28).Question = "Οδηγείτε το δίκυκλό σας και για κάποια αιτία εκνευρίζεστε υπερβολικά. Πώς ενεργείτε:"
        Erwthsh(28).Options("Οδηγείτε με μειωμένη ταχύτητα.")
        Erwthsh(28).Options("Αναπτύσσετε ταχύτητα, αδιαφορώντας για την κατάστασή σας.")
        Erwthsh(28).Options("Σταματάτε την οδήγηση μέχρι να ηρεμήσετε.", True)

        Erwthsh(29) = New Erwthsh
        Erwthsh(29).NumQuest = 30
        Erwthsh(29).Question = "Πιστεύετε ότι τα φώτα της μοτοσυκλέτας πρέπει να είναι αναμμένα και κατά τη διάρκεια της ημέρας:"
        Erwthsh(29).Options("Ναι, γιατί έτσι γίνεται ευκολότερα αντιληπτή από τους οδηγούς των άλλων οχημάτων.", True)
        Erwthsh(29).Options("Όχι, γιατί αδειάζει ο συσσωρευτής.")
        Erwthsh(29).Options("Όχι, γιατί έτσι μειώνουν την ορατότητα των οδηγών των άλλων οχημάτων.")

        Erwthsh(30) = New Erwthsh
        Erwthsh(30).NumQuest = 31
        Erwthsh(30).Question = "Αν σε μια ανάβαση με το δίκυκλό σας αντιληφθείτε ότι η σχέση που έχετε στο κιβώτιο ταχυτήτων δεν «τραβάει», τι κάνετε:"
        Erwthsh(30).Options("Ανοίγετε τέρμα το γκάζι.")
        Erwthsh(30).Options("Πατινάρετε το συμπλέκτη, ώστε να ανέβουν οι στροφές του κινητήρα.")
        Erwthsh(30).Options("Κατεβάζετε μία σχέση.", True)


        Erwthsh(31) = New Erwthsh
        Erwthsh(31).NumQuest = 32
        Erwthsh(31).Question = "Όταν τοποθετείτε μία σχάρα στο πίσω μέρος του δικύκλου, τι πρέπει να προσέχετε ιδιαίτερα:"
        Erwthsh(31).Options("Να στηρίζεται στο πλαίσιο του δικύκλου.")
        Erwthsh(31).Options("Να είναι αρκετά φαρδιά, ώστε να στερεώνονται καλά τα αντικείμενα που θα φορτώνετε.")
        Erwthsh(31).Options("Να είναι κατά το δυνατόν μπροστά και χαμηλά, ώστε να επηρεάζεται λιγότερο το κέντρο βάρους.", True)

        Erwthsh(32) = New Erwthsh
        Erwthsh(32).NumQuest = 33
        Erwthsh(32).Question = "Ο έλεγχος της ανοχής των βαλβίδων του κινητήρα του δικύκλου γίνεται:"
        Erwthsh(32).Options("Από οποιονδήποτε οδηγεί δίκυκλο.")
        Erwthsh(32).Options("Από τον οδηγό του δικύκλου.")
        Erwthsh(32).Options("Μόνο από συνεργείο που λειτουργεί νόμιμα.", True)

        Erwthsh(33) = New Erwthsh
        Erwthsh(33).NumQuest = 34
        Erwthsh(33).Question = "Ποιον θεωρείτε σωστό τρόπο για το προσπέρασμα προπορευόμενου οχήματος:"
        Erwthsh(33).Options("Από αριστερά και, αφού κάνετε γνωστή την παρουσία και την πρόθεσή σας, χρησιμοποιώντας όλη την επιτάχυνση που διαθέτετε.", True)
        Erwthsh(33).Options("Από αριστερά ή δεξιά και με μεγάλη ταχύτητα.")
        Erwthsh(33).Options("Από αριστερά και όσο πιο αργά μπορούμε.")

        Erwthsh(34) = New Erwthsh
        Erwthsh(34).NumQuest = 35
        Erwthsh(34).Question = "Γιατί είναι απαραίτητο ο δικυκλιστής να φοράει το προστατευτικό του κράνος:"
        Erwthsh(34).Options("Διότι υπάρχει κίνδυνος να πληρώσει πρόστιμο.")
        Erwthsh(34).Options("Διότι σε περίπτωση πτώσεως, οι συνέπειες χωρίς το προστατευτικό κράνος μπορεί να είναι τραγικές.", True)
        Erwthsh(34).Options("Διότι το απαιτεί ο νόμος.")

        Erwthsh(35) = New Erwthsh
        Erwthsh(35).NumQuest = 36
        Erwthsh(35).Question = "Το φως διασταυρώσεως του δικύκλου σας πρέπει να φωτίζει επαρκώς την οδό κατά την νύκτα με συνθήκες αίθριες:"
        Erwthsh(35).Options("Τουλάχιστον 20 m μπροστά από τη μοτοσυκλέτα.")
        Erwthsh(35).Options("Τουλάχιστον 10 m μπροστά από τη μοτοσυκλέτα.")
        Erwthsh(35).Options("Τουλάχιστον 40 m μπροστά από τη μοτοσυκλέτα.", True)

        Erwthsh(36) = New Erwthsh
        Erwthsh(36).NumQuest = 37
        Erwthsh(36).Question = "Γιατί είναι επικίνδυνο να οδηγείτε το δίκυκλό σας υπό την επίδραση έστω και μικρής ποσότητας οινοπνεύματος (π.χ. ένα ποτήρι μπύρας):"
        Erwthsh(36).Options("Διότι μειώνεται ο βαθμός αντιδράσεώς σας.", True)
        Erwthsh(36).Options("Διότι η μπύρα περιέχει μεγάλη ποσότητα οινοπνεύματος.")
        Erwthsh(36).Options("Διότι κινδυνεύετε να υποστείτε κυρώσεις αν σας κάνουν αλκοτέστ.")

        Erwthsh(37) = New Erwthsh
        Erwthsh(37).NumQuest = 38
        Erwthsh(37).Question = "Το ανώτατο επιτρεπόμενο όριο ταχύτητας μιας δίκυκλης μοτοσυκλέτας με κινητήρα πάνω από 125 cc, όταν κινείται σε οδό ταχείας κυκλοφορίας είναι:"
        Erwthsh(37).Options("110 km/h.", True)
        Erwthsh(37).Options("70 km/h")
        Erwthsh(37).Options("50 km/h.")

        Erwthsh(38) = New Erwthsh
        Erwthsh(38).NumQuest = 39
        Erwthsh(38).Question = "Η αλυσίδα της μοτοσυκλέτας χρειάζεται περιοδική λίπανση:"
        Erwthsh(38).Options("Όχι, γιατί έτσι μπορεί να βγει από τα γρανάζια και να ακινητοποιήσει τον πίσω τρόχο.")
        Erwthsh(38).Options("Όχι, γιατί φροντίζει ο κινητήρας για τη λίπανσή της.")
        Erwthsh(38).Options("Ναι, γιατί έτσι μειώνονται οι φθορές και η θερμοκρασία τόσο της αλυσίδας όσο και των γραναζιών μεταδόσεως της κινήσεως.", True)

        Erwthsh(39) = New Erwthsh
        Erwthsh(39).NumQuest = 40
        Erwthsh(39).Question = "Διαπιστώνεται ότι μία μοτοσυκλέτα εκπέμπει ουσίες ή προϊόντα βλαπτικά για την υγεία του ανθρώπου ή που ρυπαίνουν το περιβάλλον περισσότερο από τα επιτρεπόμενα όρια. Πώς τιμωρείται αυτή η παράβαση:"
        Erwthsh(39).Options("Μόνο με πρόστιμο.")
        Erwthsh(39).Options("Δεν έχει καμιά συνέπεια η παράβαση αυτή.")
        Erwthsh(39).Options("Με πρόστιμο και με επί τόπου αφαίρεση των στοιχείων κυκλοφορίας της μοτοσυκλέτας από το αρμόδιο όργανο που βεβαιώνει την παράβαση.", True)

        Erwthsh(40) = New Erwthsh
        Erwthsh(40).NumQuest = 41
        Erwthsh(40).Question = "Το υγρό του συσσωρευτή του δικύκλου σας χρειάζεται έλεγχο και τι είδους:"
        Erwthsh(40).Options("Δεν χρειάζεται έλεγχος.")
        Erwthsh(40).Options("Χρειάζεται έλεγχο για το αν ο συσσωρευτής είναι αρκετά φορτισμένος.")
        Erwthsh(40).Options("Ελέγχεται περιοδικά η στάθμη των υγρών του και συμπληρώνεται με αποσταγμένο νερό.", True)

        Erwthsh(41) = New Erwthsh
        Erwthsh(41).NumQuest = 42
        Erwthsh(41).Question = "Τα φώτα πορείας μιας δίτροχης μοτοσυκλέτας έχουν χρώμα:"
        Erwthsh(41).Options("Πράσινο.")
        Erwthsh(41).Options("Λευκό.", True)
        Erwthsh(41).Options("Κόκκινο.")

        Erwthsh(42) = New Erwthsh
        Erwthsh(42).NumQuest = 43
        Erwthsh(42).Question = "Διαπιστώνετε ότι το σύστημα πεδήσεως του δικύκλου σας δεν λειτουργεί αποτελεσματικά. Τι πρέπει να κάνετε:"
        Erwthsh(42).Options("Θα ζητήσετε τη βοήθεια ενός φίλου που ευκαιριακά ασχολείται με τέτοια θέματα.")
        Erwthsh(42).Options("Θα απευθυνθείτε σε συνεργείο επισκευής που λειτουργεί νόμιμα για την επισκευή και τον έλεγχο της καλής λειτουργίας.", True)
        Erwthsh(42).Options("Θα φροντίσετε να το επισκευάσετε μόνοι σας.")

        Erwthsh(43) = New Erwthsh
        Erwthsh(43).NumQuest = 44
        Erwthsh(43).Question = "Οι ντίζες γκαζιού, συμπλέκτη και φρένων του δικύκλου χρειάζονται λίπανση:"
        Erwthsh(43).Options("Χρειάζονται λίπανση όταν ο οδηγός αντιλαμβάνεται ότι αρχίζουν να σφίγγουν.")
        Erwthsh(43).Options("Όχι, γιατί ο κατασκευαστής έχει φροντίσει για τη λίπανσή τους.")
        Erwthsh(43).Options("Χρειάζονται περιοδικό έλεγχο και λίπανση γιατί διαφορετικά ξηραίνονται και κόβονται.")

        Erwthsh(44) = New Erwthsh
        Erwthsh(44).NumQuest = 45
        Erwthsh(44).Question = "Διαπιστώνεται ότι μία μοτοσυκλέτα προκαλεί, κατά την κίνηση και τη λειτουργία της, θόρυβο πέραν του επιτρεπόμενου ορίου. Πώς τιμωρείται η παράβαση αυτή:"
        Erwthsh(44).Options("Μόνο με πρόστιμο.")
        Erwthsh(44).Options("Δεν έχει καμιά συνέπεια η παράβαση αυτή.")
        Erwthsh(44).Options("Με πρόστιμο και με επί τόπου αφαίρεση των στοιχείων κυκλοφορίας της μοτοσυκλέτας από αυτόν που βεβαιώνει την παράβαση.", True)

        Erwthsh(45) = New Erwthsh
        Erwthsh(45).NumQuest = 46
        Erwthsh(45).Question = "Μία δίκυκλη μοτοσυκλέτα που έχει κινητήρα 80 cc κινείται σε αυτοκινητόδρομο. Ποιο είναι το μέγιστο επιτρεπόμενο όριο ταχύτητας με το οποίο μπορεί να κινείται:"
        Erwthsh(45).Options("80 km/h.", True)
        Erwthsh(45).Options("100 km/h.")
        Erwthsh(45).Options("45 km/h.")

        Erwthsh(46) = New Erwthsh
        Erwthsh(46).NumQuest = 47
        Erwthsh(46).Question = "Γιατί οι αποσβεστήρες κραδασμών (αμορτισέρ) του δικύκλου περιέχουν και λάδι:"
        Erwthsh(46).Options("Γιατί το λάδι δίνει ελαστικότητα στο σύστημα πεδήσεως.")
        Erwthsh(46).Options("Για να είναι αθόρυβη η λειτουργία του και χωρίς φθορές.")
        Erwthsh(46).Options("Γιατί με το λάδι επιτυγχάνεται καλύτερη απόσβεση των κραδασμών που δημιουργούνται από τις ανωμαλίες του δρόμου.", True)

        Erwthsh(47) = New Erwthsh
        Erwthsh(47).NumQuest = 48
        Erwthsh(47).Question = "Η ειδική ζώνη που φοράει ο δικυκλιστής στη μέση του χρησιμεύει:"
        Erwthsh(47).Options("Για να στηρίζεται καλύτερα στο δίκυκλο.")
        Erwthsh(47).Options("Για να συγκρατεί τη σπονδυλική του στήλη, να προστατεύει τα νεφρά και τα υπόλοιπα όργανα του σώματός του στην περιοχή της μέσης.")
        Erwthsh(47).Options("Για λόγους αισθητικής.")

        Erwthsh(48) = New Erwthsh
        Erwthsh(48).NumQuest = 49
        Erwthsh(48).Question = "Το φως πορείας (ή τα φώτα πορείας αν είναι δύο) του δικύκλου πρέπει να φωτίζει (ή να φωτίζουν) επαρκώς την οδό κατά τη νύκτα, όταν οι συνθήκες είναι αίθριες, σε απόσταση:"
        Erwthsh(48).Options("Τουλάχιστον 100 m μπροστά από το δίκυκλο.", True)
        Erwthsh(48).Options("Τουλάχιστον 50 m μπροστά από το δίκυκλο.")
        Erwthsh(48).Options("Τουλάχιστον 70 m μπροστά από το δίκυκλο.")

        Erwthsh(49) = New Erwthsh
        Erwthsh(49).NumQuest = 50
        Erwthsh(49).Question = "Διαπιστώνεται ότι ο οδηγός μιας μοτοσυκλέτας οδηγεί για επίδειξη ικανότητας και εντυπωσιασμό ή εκτελεί αυτοσχέδιους αγώνες. Πώς τιμωρείται μία τέτοια παράβαση:"
        Erwthsh(49).Options("Μόνο με πρόστιμο.")
        Erwthsh(49).Options("Με πρόστιμο και με επί τόπου αφαίρεση των στοιχείων κυκλοφορίας της μοτοσυκλέτας και της άδειας ικανότητας του οδηγού από αυτόν που βεβαιώνει την παράβαση για 30 ημέρες.", True)
        Erwthsh(49).Options("Με πρόστιμο και αφαίρεση επί τόπου της άδειας κυκλοφορίας.")

        Erwthsh(50) = New Erwthsh
        Erwthsh(50).NumQuest = 51
        Erwthsh(50).Question = "Αν με το δίκυκλό σας μεταφέρετε κάποιο μεγάλο αντικείμενο, τότε αυτό επιτρέπεται να προεξέχει:"
        Erwthsh(50).Options("Και από τις δύο πλευρές (δεξιά και αριστερά) του δικύκλου, λιγότερο από 0,50 m.")
        Erwthsh(50).Options("Από τις πλευρές του δικύκλου ή του εμπρός ή του πίσω ακραίου σημείου, λιγότερο από 0,50 m.", True)
        Erwthsh(50).Options("Μόνο από την πίσω πλευρά του δικύκλου, λιγότερο από 0,50 m.")

        Erwthsh(51) = New Erwthsh
        Erwthsh(51).NumQuest = 52
        Erwthsh(51).Question = "Οδηγώντας τη μοτοσυκλέτα σας δεν επιτρέπεται:"
        Erwthsh(51).Options("Να κινείσθε στο δεξιό άκρο του οδοστρώματος.")
        Erwthsh(51).Options("Να χρησιμοποιείτε ακουστικά που έχουν συνδεθεί με φορητό ραδιόφωνο ή μαγνητόφωνο.", True)
        Erwthsh(51).Options("Να κρατάτε το τιμόνι της με τα δυο σας χέρια.")

        Erwthsh(52) = New Erwthsh
        Erwthsh(52).NumQuest = 53
        Erwthsh(52).Question = "Μετά από μια πτώση ή μικρή σύγκρουση που δεν έχει συνέπειες για τους επιβάτες της μοτοσυκλέτας, τι πρέπει να κάνει ο οδηγός της μοτοσυκλέτας:"
        Erwthsh(52).Options("Να φροντίσει για τον εαυτό του, τον συνεπιβάτη του και να συνεχίσει το ταξίδι του εφόσον ελέγξει προσεκτικά τη λειτουργία της μοτοσυκλέτας του και διαπιστώσει ότι μπορεί να την οδηγήσει με ασφάλεια.", True)
        Erwthsh(52).Options("Να μεταφέρει τη μοτοσυκλέτα στην άκρη του δρόμου και να συνεχίσει το ταξίδι του με άλλο μέσο.")
        Erwthsh(52).Options("Να μεταβεί για κάθε ενδεχόμενο σε εφημερεύον νοσοκομείο για εξετάσεις.")

        Erwthsh(53) = New Erwthsh
        Erwthsh(53).NumQuest = 54
        Erwthsh(53).Question = "Γιατί ο δικυκλιστής δεν πρέπει να κάνει επιδείξεις στο δρόμο με το δίκυκλο που οδηγεί:"
        Erwthsh(53).Options("Γιατί κινδυνεύει να πάρει κλήση από το όργανο της Τροχαίας.")
        Erwthsh(53).Options("Γιατί ενοχλούνται αυτοί που τον βλέπουν.")
        Erwthsh(53).Options("Γιατί οι ενέργειες αυτές έχουν σημαντικό βαθμό επικινδυνότητας, οι δρόμοι χρησιμοποιούνται από όλους και δεν πρέπει να απειλούμε τη σωματική ακεραιότητα και τη ζωή των άλλων.", True)

        Erwthsh(54) = New Erwthsh
        Erwthsh(54).NumQuest = 55
        Erwthsh(54).Question = "Πώς πραγματοποιείτε (παίρνετε) με τη μοτοσυκλέτα σας μια ανοικτή στροφή:"
        Erwthsh(54).Options("Διαγράφετε τη μεγαλύτερη δυνατή καμπύλη, πάντα μέσα στη λωρίδα κινήσεώς σας, με σταθερή ταχύτητα.", True)
        Erwthsh(54).Options("Στρίβετε με συνεχείς μικρές γωνίες.")
        Erwthsh(54).Options("Διαγράφετε μία καμπύλη αυξάνοντας ταχύτητα.")

        Erwthsh(55) = New Erwthsh
        Erwthsh(55).NumQuest = 56
        Erwthsh(55).Question = "Σε ένα σχηματισμό δικύκλων (ομαδική οδήγηση), ποιο δίκυκλο παίρνει την τελευταία θέση:"
        Erwthsh(55).Options("Το δίκυκλο που πηγαίνει πιο αργά.")
        Erwthsh(55).Options("Το δίκυκλο που μπορεί να αναπτύξει τη μεγαλύτερη ταχύτητα.", True)
        Erwthsh(55).Options("Οποιοδήποτε δίκυκλο.")

        Erwthsh(56) = New Erwthsh
        Erwthsh(56).NumQuest = 57
        Erwthsh(56).Question = "Οδηγώντας με τη μοτοσυκλέτα όταν βρέχει, τι πρέπει να έχετε υπόψη σας για να οδηγείτε με ασφάλεια:"
        Erwthsh(56).Options("Επειδή η απόσταση ακινητοποιήσεως μεγαλώνει σε περίπτωση πεδήσεως, πρέπει να τηρείτε μεγαλύτερες αποστάσεις από ό,τι συνήθως.", True)
        Erwthsh(56).Options("Να αποφεύγετε τα σημεία του δρόμου που έχουν πολύ νερό.")
        Erwthsh(56).Options("Να μην χρησιμοποιείτε το μπροστινό φρένο.")

        Erwthsh(57) = New Erwthsh
        Erwthsh(57).NumQuest = 58
        Erwthsh(57).Question = "Σε περίπτωση ανάγκης για άμεση ακινητοποίηση της μοτοσυκλέτας σας, πόση πίεση ασκείτε στα φρένα της:"
        Erwthsh(57).Options("Τη μεγαλύτερη που δεν μπλοκάρει τους τροχούς.", True)
        Erwthsh(57).Options("Δεν υπάρχει όριο.")
        Erwthsh(57).Options("Τόση ώστε να ακινητοποιηθεί ο πίσω τροχός.")

        Erwthsh(58) = New Erwthsh
        Erwthsh(58).NumQuest = 59
        Erwthsh(58).Question = "Οδηγείτε τη μοτοσυκλέτα σας με σταθερή ταχύτητα και το σύστημα πεδήσεως βρίσκεται σε καλή κατάσταση. Από τι εξαρτάται η απόσταση ακινητοποιήσεως της μοτοσυκλέτας:"
        Erwthsh(58).Options("Από την κατάσταση του οδοστρώματος, των ελαστικών σας και τις καιρικές συνθήκες.", True)
        Erwthsh(58).Options("Από τις καιρικές συνθήκες.")
        Erwthsh(58).Options("Από τον τύπο των φρένων.")

        Erwthsh(59) = New Erwthsh
        Erwthsh(59).NumQuest = 60
        Erwthsh(59).Question = "Πρέπει να αλλάζετε την πίεση των ελαστικών ανάλογα με τον καιρό:"
        Erwthsh(59).Options("Ναι. Αυξάνετε την πίεση με ζεστό καιρό.")
        Erwthsh(59).Options("Όχι. Χρησιμοποιείτε την ίδια πίεση πάντα, προσέχοντας η μέτρηση της πιέσεως να γίνεται όταν τα λάστιχα είναι κρύα.")
        Erwthsh(59).Options("Ναι. Αυξάνετε την πίεση σε κρύο καιρό.")

        Erwthsh(60) = New Erwthsh
        Erwthsh(60).NumQuest = 61
        Erwthsh(60).Question = "Ποιοι από τους παρακάτω ελέγχους, που αφορούν στο δίκυκλό σας, πρέπει να γίνονται σε εξειδικευμένο συνεργείο που λειτουργεί νόμιμα:"
        Erwthsh(60).Options("Έλεγχος της τάσεως της αλυσίδας μόνον.")
        Erwthsh(60).Options("Έλεγχος του αναφλεκτήρα, της τάσεως της αλυσίδας και ειδικά ο έλεγχος του εξαεριωτήρα.", True)
        Erwthsh(60).Options("Έλεγχος αναφλεκτήρα μόνον.")

        Erwthsh(61) = New Erwthsh
        Erwthsh(61).NumQuest = 62
        Erwthsh(61).Question = "Για την ταχύτερη δυνατή ακινητοποίηση της μοτοσυκλέτας σας ποιος τροχός πρέπει να μπλοκάρει:"
        Erwthsh(61).Options("Ο οπίσθιος τροχός.")
        Erwthsh(61).Options("Κανένας τροχός.", True)
        Erwthsh(61).Options("Ο εμπρόσθιος τροχός.")

        Erwthsh(62) = New Erwthsh
        Erwthsh(62).NumQuest = 63
        Erwthsh(62).Question = "Ποια θεωρείται η σωστή θέση κατά την οδήγηση του δικύκλου:"
        Erwthsh(62).Options("Με τα γόνατα σφιγμένα στη δεξαμενή βενζίνης, τα πόδια να πατάνε καλά στα υποπόδια και τα χέρια να κρατάνε σταθερά το τιμόνι.", True)
        Erwthsh(62).Options("Με τα γόνατα ανοικτά, γιατί έτσι επηρεάζεται το κέντρο βάρους ευκολότερα.")
        Erwthsh(62).Options("Δεν έχει σημασία η στάση.")

        Erwthsh(63) = New Erwthsh
        Erwthsh(63).NumQuest = 64
        Erwthsh(63).Question = "Σε μία κατάβαση με σημαντική κλίση ποια σχέση του κιβωτίου ταχυτήτων της μοτοσυκλέτας χρησιμοποιείτε:"
        Erwthsh(63).Options("Την πρώτη.")
        Erwthsh(63).Options("Εκείνη με την οποία ανεβαίνετε το ίδιο τμήμα του δρόμου ή τμήμα άλλου δρόμου με παρόμοιες κλίσεις.", True)
        Erwthsh(63).Options("Τη δεύτερη.")

        Erwthsh(64) = New Erwthsh
        Erwthsh(64).NumQuest = 65
        Erwthsh(64).Question = "Οι αποσβεστήρες κραδασμών της μοτοσυκλέτας σας παρουσιάζουν διαρροή λαδιού. Τι κάνετε:"
        Erwthsh(64).Options("Δεν ανησυχείτε άμεσα, γιατί περιέχουν αρκετό λάδι και απαιτείται αρκετός χρόνος για να φθαρούν από έλλειψη λαδιού.")
        Erwthsh(64).Options("Αφενός μεν προσέχετε να μην φθάσει το λάδι στα φρένα ή στους τροχούς και αφετέρου επισκευάζετε αμέσως τη διαρροή γιατί αλλάζει η συμπεριφορά της μοτοσυκλέτας.", True)
        Erwthsh(64).Options("Προσέχετε να μη φθάσει το λάδι στα φρένα ή στους τροχούς.")

        Erwthsh(65) = New Erwthsh
        Erwthsh(65).NumQuest = 66
        Erwthsh(65).Question = "Σε περίπτωση που χρησιμοποιείτε διαφορετικού τύπου αναφλεκτήρα στη μοτοσυκλέτα σας από αυτόν που προβλέπει ο κατασκευαστής της, τι μπορεί να συμβεί:"
        Erwthsh(65).Options("Να μη λειτουργεί το σύστημα πεδήσεως.")
        Erwthsh(65).Options("Να υποστεί βλάβη ο κινητήρας.")
        Erwthsh(65).Options("Να μη λειτουργεί ο κινητήρας και να χαλάσει το σύστημα αναφλέξεως.", True)

        Erwthsh(66) = New Erwthsh
        Erwthsh(66).NumQuest = 67
        Erwthsh(66).Question = "malaka16"
        Erwthsh(66).Options("ok")
        Erwthsh(66).Options("ok1")
        Erwthsh(66).Options("ok2")
        Erwthsh(66).Options("ok3", True)


        Dim Choice As Integer
        While True
            Console.Clear()
            Console.WriteLine("---------- / Menu \ --------")
            Console.WriteLine("1) Διάβασμα Ερωτήσεων")
            Console.WriteLine("2) Τεστ")
            Console.WriteLine("3) Exit")
            Console.WriteLine("---------------------------------")
            Console.WriteLine("Επέλεξε: ")
            Choice = Console.ReadLine
            Select Case Choice
                Case 1
                    Menu_ReadQuestion(Erwthsh)
                Case 2
                Case 3
                    Exit While
                Case Else
                    Continue While
            End Select
        End While


    End Sub
    Sub Menu_ReadQuestion(Erwthseis() As Erwthsh)

        While True
            Dim Selides(1) As Integer
            Dim Quests() As Erwthsh
            Console.Clear()
            Console.WriteLine("---------------/ Προσαρμογή Διαβάσματως \----------------")
            Console.WriteLine("Η ερωτήσεις κατά σείρα είναι: (" & 1 & " - " & Erwthseis.Count & ")")
            Console.WriteLine("Απο ποια Ερώτηση θέλετε να ξεκινήσετε?")
            Selides(0) = Console.ReadLine - 1
            Console.WriteLine()
            Console.WriteLine("Σε ποια ερώτηση  θέλετε να Τερματίσετε το Διάβασμα?")
            Selides(1) = Console.ReadLine - 1
            Quests = SelidesErwthsewn(Erwthseis, Selides)
            Console.WriteLine("Θέλετε να ανακατέψω της Ερωτήσεις ?")
            Console.WriteLine("Ναι(Υ),Όχι(Χ),Exit(E),Απο την Αρχή(ότι δίποτε):")
            Dim str As String = Console.ReadLine
            If str = "Y" Then
                Quests = ErwthshRandom(Erwthseis)
            ElseIf str = "X" Then
            ElseIf str = "E" Then
                Exit Sub
            Else
                Continue While
            End If
            Console.WriteLine("Θέλετε να ανακατέψω της Απάντησεις απο κάθε ερώτηση ?")
            Console.WriteLine("Ναι(Υ),Όχι(Χ),Exit(E),Απο την Αρχή(ότι δίποτε):")
            Dim str1 As String = Console.ReadLine
            If str1 = "Y" Then
                Quests = AnakatemaAnswer(Quests)
                KataSeira(Quests)
                Exit While
            ElseIf str = "X" Then
                KataSeira(Quests)
                Exit While
            ElseIf str = "E" Then
                Exit Sub
            Else
                Continue While
            End If

        End While

    End Sub
    Function SelidesErwthsewn(Erwthseis() As Erwthsh, Selides() As Integer) As Erwthsh()
        Dim Quests(Selides(1) - Selides(0)) As Erwthsh
        Dim index As Integer = 0
        For i = Selides(0) To Selides(1)
            Quests(index) = Erwthseis(i)
            index += 1
        Next
        Return Quests
    End Function
    Function AnakatemaAnswer(ByRef QuestLink() As Erwthsh) As Erwthsh()
        Dim Index As Integer
        Dim Answer As Erwthsh.Apanthsh
        Dim Erwthseis(QuestLink.Count - 1) As Erwthsh
        Randomize()
        For i = 0 To QuestLink.Count - 1
            For j = 0 To QuestLink(i).Apanthseis.Count - 1
                Index = Int(QuestLink(i).Apanthseis.Count * Rnd())

                Answer = QuestLink(i).Apanthseis(j)
                QuestLink(i).Apanthseis(j) = QuestLink(i).Apanthseis(Index)
                QuestLink(i).Apanthseis(Index) = Answer

            Next
            Erwthseis(i) = QuestLink(i)
        Next
        Return Erwthseis
    End Function
    Function ErwthshRandom(QuestLink() As Erwthsh) As Erwthsh()
        Dim index, indexQ As Integer
        Dim Listindex As New List(Of Integer)
        Dim ErwthseisRandom(QuestLink.Count - 1) As Erwthsh
        Randomize()
        While True
            Do
                index = Int((QuestLink.Count) * Rnd())
            Loop Until Listindex.Contains(index) = False
            Listindex.Add(index)
            ErwthseisRandom(indexQ) = QuestLink(index)
            indexQ += 1
            If Listindex.Count - 1 = QuestLink.Count - 1 Then
                Exit While
            End If
        End While
        Return ErwthseisRandom
    End Function
    Sub ShowErwthshApanthseis(ErwthshLink As Erwthsh)
        Console.ForegroundColor = ConsoleColor.Cyan
        Console.WriteLine(ErwthshLink.Question)
        Console.WriteLine()
        Console.ForegroundColor = ConsoleColor.Yellow
        Console.WriteLine("Απαντήσεις:")
        Console.WriteLine()

        For i = 0 To ErwthshLink.Apanthseis.Count - 1

            If ErwthshLink.Apanthseis(i).Correct = True Then
                Console.ForegroundColor = ConsoleColor.Green
                Console.WriteLine(i + 1 & ") " & ErwthshLink.Apanthseis(i).Apanthsh & " (" & Char.ConvertFromUtf32(&H2713) & ")")
            Else
                Console.ForegroundColor = ConsoleColor.DarkRed
                Console.WriteLine(i + 1 & ") " & ErwthshLink.Apanthseis(i).Apanthsh & " (" & Char.ConvertFromUtf32(&H2717) & ")")
            End If

            Console.ResetColor()
        Next

    End Sub
    Sub KataSeira(Erwthseis() As Erwthsh)
        For Each Erwthsh In Erwthseis
            Console.Clear()
            Console.WriteLine()
            Console.WriteLine("---------------------------------------------/ Ερώτηση: " & Erwthsh.NumQuest & " \---------------------------------------------------------")
            Console.WriteLine()
            ShowErwthshApanthseis(Erwthsh)
            Console.WriteLine()
            Console.WriteLine("---------------------------------------------------------------------------------------------------------------------")
            Console.ReadLine()
        Next

    End Sub
End Module
