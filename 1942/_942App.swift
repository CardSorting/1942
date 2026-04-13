//
//  _942App.swift
//  1942
//
//  Created by bozoegg on 4/13/26.
//

import SwiftUI
import CoreData

@main
struct _942App: App {
    let persistenceController = PersistenceController.shared

    var body: some Scene {
        WindowGroup {
            ContentView()
                .environment(\.managedObjectContext, persistenceController.container.viewContext)
        }
    }
}
