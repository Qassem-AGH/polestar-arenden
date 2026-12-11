import type { Case, CaseType } from '../../api/types'

// Värdena i formuläret för ett ärende. Ligger i en egen fil, så att CaseForm.tsx bara exporterar komponenten.

export const carModels = ['Polestar 2', 'Polestar 3', 'Polestar 4']
export const faultTypes = ['Batteri', 'Laddning', 'Drivlina', 'Elektronik', 'Kaross', 'Övrigt']

// Fälten är text medan man skriver. De görs om till siffror när formuläret skickas.
export type CaseFormValues = {
  vin: string
  carModel: string
  mileage: string
  faultType: string
  estimatedCost: string
  proposedType: CaseType
  faultDescription: string
  carAtWorkshop: boolean
}

export const emptyCaseForm: CaseFormValues = {
  vin: '',
  carModel: carModels[0],
  mileage: '',
  faultType: faultTypes[0],
  estimatedCost: '',
  proposedType: 'Warranty',
  faultDescription: '',
  carAtWorkshop: false,
}

// Ett sparat ärende som startvärden när verkstaden ändrar eller kompletterar det.
export function caseToForm(theCase: Case): CaseFormValues {
  return {
    vin: theCase.vin,
    carModel: theCase.carModel,
    mileage: theCase.mileage === null ? '' : String(theCase.mileage),
    faultType: theCase.faultType,
    estimatedCost: theCase.estimatedCost === null ? '' : String(theCase.estimatedCost),
    proposedType: theCase.proposedType,
    faultDescription: theCase.faultDescription,
    carAtWorkshop: theCase.carAtWorkshop,
  }
}
