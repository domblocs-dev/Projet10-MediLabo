namespace MediLabo.Risque.Models;

public record DossierTrouve(PatientDto Patient, List<NoteDto> Notes);
public record PatientInconnu(int PatId);
public record ServiceEnErreur(string Service);

// Les trois issues de la lecture du dossier : le compilateur vérifie que chaque switch les traite toutes.
public union ReponseDossier(DossierTrouve, PatientInconnu, ServiceEnErreur);